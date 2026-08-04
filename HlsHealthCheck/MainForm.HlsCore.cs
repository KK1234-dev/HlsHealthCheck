using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;

namespace HlsHealthCheck
{
    public partial class MainForm
    {
        //任意ヘッダ（静的に保持して各リクエストへ送る）
        private static string S_AUTH = "", S_REFERER = "", S_COOKIE = "";

        private static void AddCustomHeaders(HttpRequestMessage req)
        {
            if (!string.IsNullOrWhiteSpace(S_AUTH)) req.Headers.TryAddWithoutValidation("Authorization", S_AUTH);
            if (!string.IsNullOrWhiteSpace(S_REFERER)) req.Headers.TryAddWithoutValidation("Referer", S_REFERER);
            if (!string.IsNullOrWhiteSpace(S_COOKIE)) req.Headers.TryAddWithoutValidation("Cookie", S_COOKIE);
        }

        //HTTP / HLS 基本 
        private static async Task<(int Status, long TtfbMs, string? ContentType, string? AllowOrigin, bool BodyStartsWithExtm3u)>
            ProbeHeadersAndTtfbAsync(HttpClient http, string url, CancellationToken token)
        {
            //非シークのHTTPストリーム対応：先頭は順次読みで判定する
            var sw = Stopwatch.StartNew();
            using var req = new HttpRequestMessage(HttpMethod.Get, url);
            req.Headers.TryAddWithoutValidation("Origin", "https://example.com");
            AddCustomHeaders(req);
            using var resp = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, token);
            var status = (int)resp.StatusCode;
            var ct = resp.Content.Headers.ContentType?.MediaType;
            string? acao = null;
            if (resp.Headers.TryGetValues("Access-Control-Allow-Origin", out var vals))
                acao = vals.FirstOrDefault();

            using var stream = await resp.Content.ReadAsStreamAsync(token);
            var headBuf = new byte[16];
            int read = 0;
            try
            {
                //まず1バイト読めた時点をTTFBとする
                read = await stream.ReadAsync(headBuf, 0, 1, token);
                sw.Stop();
                if (read > 0)
                {
                    //先頭判定のために追加読み（最大16Bまで）
                    read += await stream.ReadAsync(headBuf, 1, headBuf.Length - 1, token);
               }
            }
            catch
            {
                sw.Stop();
            }

            bool isExtm3u = false;
            if (read > 0)
                {
    var s = Encoding.UTF8.GetString(headBuf, 0, read)
                                          .TrimStart('\uFEFF', ' ', '\t', '\r', '\n')
                                          .ToUpperInvariant();
    isExtm3u = s.StartsWith("#EXTM3U");
                }

            return (status, sw.ElapsedMilliseconds, ct, acao, isExtm3u);
        }

        private static bool LooksVod(string? body)
        {
            if (string.IsNullOrEmpty(body)) return false;
            if (body.IndexOf("#EXT-X-ENDLIST", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return Regex.IsMatch(body, @"#EXT-X-PLAYLIST-TYPE\s*:\s*VOD", RegexOptions.IgnoreCase);
        }

        private static async Task<(string? VariantUrl, double TargetDuration)> ResolveVariantAsync(HttpClient http, string m3u8Url, CancellationToken token)
        {
            var (body, _) = await GetStringAsync(http, m3u8Url, token);
            if (string.IsNullOrEmpty(body)) return (m3u8Url, 6.0);

            var bestVariant = FindHighestBandwidthVariantUri(body);
            var variantUrl = string.IsNullOrEmpty(bestVariant)
                ? m3u8Url
                : CombineUrl(m3u8Url, bestVariant);
            var (vBody, _) = await GetStringAsync(http, variantUrl, token);
            var td = ParseTargetDuration(vBody);
            return (variantUrl, td > 0 ? td : 6.0);
        }

        internal static string? FindHighestBandwidthVariantUri(string? body)
        {
            if (string.IsNullOrWhiteSpace(body)) return null;

            var lines = body.Replace("\r", "").Split('\n');
            string? bestVariant = null;
            long bestBandwidth = -1;

            for (int i = 0; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                if (!line.StartsWith("#EXT-X-STREAM-INF", StringComparison.OrdinalIgnoreCase)) continue;

                var bandwidth = ParseBandwidth(line);
                for (int j = i + 1; j < lines.Length; j++)
                {
                    var candidate = lines[j].Trim();
                    if (candidate.Length == 0) continue;
                    if (candidate.StartsWith("#")) break;

                    if (bandwidth > bestBandwidth)
                    {
                        bestBandwidth = bandwidth;
                        bestVariant = candidate;
                    }
                    break;
                }
            }

            return bestVariant;
        }

        private static long ParseBandwidth(string streamInfLine)
        {
            var m = Regex.Match(streamInfLine, @"BANDWIDTH\s*=\s*(\d+)");
            return m.Success ? long.Parse(m.Groups[1].Value) : -1;
        }

        private static double ParseTargetDuration(string? body)
        {
            if (string.IsNullOrEmpty(body)) return 0;
            var m = Regex.Match(body, @"#EXT-X-TARGETDURATION\s*:\s*(\d+)", RegexOptions.IgnoreCase);
            return m.Success ? double.Parse(m.Groups[1].Value) : 0;
        }

        private static async Task<string> CheckStoppedAsync(HttpClient http, string variantUrl, double targetDur, bool partAware, CancellationToken token)
        {
            var (body1, _) = await GetStringAsync(http, variantUrl, token);
            var last1 = GetLastMarker(body1, partAware);
            if (LooksVod(body1)) return "N/A（VOD／ENDLIST）";
            if (string.IsNullOrEmpty(last1)) return "N/A（末尾要素なし／簡易リストの可能性）";

            //PARTを見る場合は待機を短縮（目安：Td/2 以上・最短2s）
            int waitMs = partAware ? Math.Max((int)(targetDur * 500), 2000)
                                               : Math.Max((int)(targetDur * 1000), 3000);
            await Task.Delay(waitMs, token);

            var (body2, _) = await GetStringAsync(http, variantUrl, token);
            var last2 = GetLastMarker(body2, partAware);

            if (LooksVod(body2)) return "N/A（VOD／ENDLIST）";
            if (string.IsNullOrEmpty(last2)) return "WARN（再取得でセグメントが見つからず）";
            if (last1 == last2)
                                return partAware
                                    ? $"NG（末尾未更新：PART/SEG共に変化なし／Td={targetDur:F0}s）"
                                    : $"NG（末尾未更新：SEGのみ／Td={targetDur:F0}s）";
                        return partAware
                            ? $"OK（更新確認：PART/SEGのいずれか更新／Td={targetDur:F0}s）"
                            : $"OK（更新確認：SEG更新／Td={targetDur:F0}s）";
        }

        private static async Task<string?> TryGetLastSegmentUrlAsync(HttpClient http, string variantUrl, CancellationToken token)
        {
            var (body, _) = await GetStringAsync(http, variantUrl, token);
            var seg = GetLastSegment(body);
            return string.IsNullOrEmpty(seg) ? null : CombineUrl(variantUrl, seg);
        }

        //末尾マーカー（PART優先 or セグメント）
        internal static string GetLastMarker(string? m3u8Body, bool includeParts)
        {
            if (string.IsNullOrEmpty(m3u8Body)) return "";
            var lines = m3u8Body.Replace("\r", "").Split('\n');
            string lastPart = "";
            string lastSeg = "";
            for (int i = 0; i < lines.Length; i++)
            {
                var l = lines[i].Trim();
                if (includeParts && l.StartsWith("#EXT-X-PART", StringComparison.OrdinalIgnoreCase))
                {
                    var uri = ExtractAttr(l, "URI");
                    if (!string.IsNullOrEmpty(uri)) lastPart = "PART:" + uri;
                }
                if (l.StartsWith("#EXTINF:", StringComparison.OrdinalIgnoreCase))
                {
                    var segment = FindUriAfter(lines, i);
                    if (!string.IsNullOrEmpty(segment)) lastSeg = "SEG:" + segment;
                }
            }
            return includeParts && !string.IsNullOrEmpty(lastPart) ? lastPart : lastSeg;
        }

        internal static string GetLastSegment(string? m3u8Body)
        {
            if (string.IsNullOrEmpty(m3u8Body)) return "";
            var lines = m3u8Body.Replace("\r", "").Split('\n');
            string lastSegment = "";
            for (int i = 0; i < lines.Length; i++)
            {
                var l = lines[i].Trim();
                if (!l.StartsWith("#EXTINF:", StringComparison.OrdinalIgnoreCase)) continue;

                var segment = FindUriAfter(lines, i);
                if (!string.IsNullOrEmpty(segment)) lastSegment = segment;
            }
            return lastSegment;
        }

        private static string FindUriAfter(string[] lines, int tagIndex)
        {
            for (int i = tagIndex + 1; i < lines.Length; i++)
            {
                var candidate = lines[i].Trim();
                if (candidate.Length == 0) continue;
                if (candidate.StartsWith("#EXTINF:", StringComparison.OrdinalIgnoreCase)) return "";
                if (candidate.StartsWith("#")) continue;
                return candidate;
            }
            return "";
        }

        private static async Task<string> CheckRangeAsync(HttpClient http, string url, CancellationToken token)
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, url);
            req.Headers.Range = new RangeHeaderValue(0, 1);
            AddCustomHeaders(req);
            try
            {
                using var resp = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, token);
                var code = (int)resp.StatusCode;
                string acRange = resp.Headers.TryGetValues("Accept-Ranges", out var v1) ? (v1.FirstOrDefault() ?? "") : "";
                string contentRange = resp.Content.Headers.TryGetValues("Content-Range", out var v2) ? (v2.FirstOrDefault() ?? "") : "";
                bool bytesAccept = acRange.IndexOf("bytes", StringComparison.OrdinalIgnoreCase) >= 0;
                bool hasContentRange = !string.IsNullOrEmpty(contentRange);

                if (code == 206) return "OK（206応答）";
                if (code == 200)
                {
                    //200でも Accept-Ranges: bytes や Content-Range が出る実装はWARN扱いにしておく
                    return bytesAccept || hasContentRange
                        ? "WARN（200応答／Accept-Ranges: bytes）"
                        : "NG（200応答／Range無効）";
                }
                if (code == 416)
                {
                    //範囲不正だが Range 自体はサポートされている場合
                    return bytesAccept || hasContentRange
                        ? "WARN（416応答／範囲不正だがRange対応）"
                        : "NG（HTTP 416）";
                }
                return $"NG（HTTP {code}）";
            }
            catch (Exception ex) { return $"NG（{ex.GetType().Name}）"; }
        }

        private static async Task<(double Mbps, int Bytes, long Ms)> MeasureThroughputAsync(HttpClient http, string url, int nBytes, CancellationToken token)
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, url);
            req.Headers.Range = new RangeHeaderValue(0, nBytes - 1);
            AddCustomHeaders(req);
            var sw = Stopwatch.StartNew();
            try
            {
                using var resp = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, token);
                using var stream = await resp.Content.ReadAsStreamAsync(token);
                int total = 0;
                var buf = new byte[32 * 1024];
                while (total < nBytes)
                {
                    int want = Math.Min(buf.Length, nBytes - total);
                    int r = await stream.ReadAsync(buf, 0, want, token);
                    if (r <= 0) break;
                    total += r;
                }
                sw.Stop();
                var ms = Math.Max(sw.ElapsedMilliseconds, 1);
                double mbps = (total * 8.0) / ms / 1000.0;
                return (mbps, total, ms);
            }
            catch { sw.Stop(); return (0, 0, sw.ElapsedMilliseconds); }
        }

        private static async Task<(double MedianMbps, int Bytes, long Ms, List<double> Samples)> MeasureThroughputMultiAsync(
            HttpClient http, string url, int nBytes, int attempts, CancellationToken token)
        {
            var samples = new List<double>();
            int lastBytes = 0;
            long lastMs = 0;
            attempts = Math.Max(1, Math.Min(10, attempts));
            for (int i = 0; i < attempts; i++)
            {
                var r = await MeasureThroughputAsync(http, url, nBytes, token);
                if (r.Mbps > 0) samples.Add(r.Mbps);
                lastBytes = r.Bytes;
                lastMs = r.Ms;
            }
            double median = ComputeMedian(samples);
            return (median, lastBytes, lastMs, samples);
        }

        internal static double ComputeMedian(IEnumerable<double> values)
        {
            var sorted = values.OrderBy(value => value).ToArray();
            if (sorted.Length == 0) return 0.0;

            var middle = sorted.Length / 2;
            return sorted.Length % 2 == 0
                ? (sorted[middle - 1] + sorted[middle]) / 2.0
                : sorted[middle];
        }

        private static async Task<(string? Body, int Status)> GetStringAsync(HttpClient http, string url, CancellationToken token)
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, url);
            AddCustomHeaders(req);
            using var resp = await http.SendAsync(req, token);
            var s = await resp.Content.ReadAsStringAsync();
            return (s, (int)resp.StatusCode);
        }

        internal static string CombineUrl(string baseUrl, string relative)
        {
            try { return new Uri(new Uri(baseUrl), relative).ToString(); }
            catch { return relative; }
        }
    }
}
