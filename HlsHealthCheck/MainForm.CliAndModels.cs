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
        //しきい値（外部設定で上書き可）: exeと同じフォルダの hls_diag_settings.json を読む
        private static Thresholds TH = new Thresholds();

        //CLI (監視向け) 
        public sealed class CliOptions
        {
            public string Url { get; set; } = "";
            public string UserAgent { get; set; } = "StreamingDiag/1.0";
            public string Auth { get; set; } = "";
            public string Referer { get; set; } = "";
            public string Cookie { get; set; } = "";
            public int RangeBytes { get; set; } = 1024 * 1024; //1MB
            public int Attempts { get; set; } = 3;
            public bool IncludeParts { get; set; } = false; //LL-HLS
            public static CliOptions FromArgs(string[] args)
            {
                var opt = new CliOptions();
                foreach (var a in args)
                {
                    if (string.IsNullOrWhiteSpace(a)) continue;
                    var kv = a.Split('=', 2);
                    var key = kv[0].Trim();
                    var val = kv.Length > 1 ? kv[1].Trim() : "";
                    switch (key.ToLowerInvariant())
                    {
                        case "--url": case "-u": opt.Url = val; break;
                        case "--ua": opt.UserAgent = val; break;
                        case "--auth": opt.Auth = val; break;
                        case "--referer": case "--ref": opt.Referer = val; break;
                        case "--cookie": opt.Cookie = val; break;
                        case "--rangebytes": case "--bytes": opt.RangeBytes = int.TryParse(val, out var b) ? Math.Max(64 * 1024, b) : opt.RangeBytes; break;
                        case "--attempts": case "-n": opt.Attempts = int.TryParse(val, out var n) ? Math.Max(1, Math.Min(10, n)) : opt.Attempts; break;
                        case "--parts": opt.IncludeParts = true; break;
                    }
                }
                return opt;
            }
        }

        public static async Task<int> RunCliAsync(CliOptions opt, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(opt.Url))
            {
                Console.WriteLine(SerializeCliError("--url is required"));
                return 3;
            }
            LoadThresholds();

            //任意ヘッダーを静的ストレージに保持
            S_AUTH = opt.Auth ?? "";
            S_REFERER = opt.Referer ?? "";
            S_COOKIE = opt.Cookie ?? "";

            using var handler = new HttpClientHandler
            {
                AllowAutoRedirect = true,
                AutomaticDecompression = System.Net.DecompressionMethods.GZip
                        | System.Net.DecompressionMethods.Deflate
                        | System.Net.DecompressionMethods.Brotli
            };
            using var http = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(15) };
            http.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", opt.UserAgent ?? "StreamingDiag/1.0");

            //基本プローブ（TTFB／ContentType／先頭 #EXTM3U 判定）
            var baseProbe = await ProbeHeadersAndTtfbAsync(http, opt.Url, token);
            var status = baseProbe.Status;
            var ttfbMs = baseProbe.TtfbMs;
            var contentType = baseProbe.ContentType ?? "";

            //HLS 処理フロー
            string stopResult = "N/A";
            string rangeVerdict = "N/A";
            string corsVerdict = "N/A";
            string ready = "N/A";
            double latencySec = -1;
            string? variantUrl = null;
            string? lastSegUrl = null;

            bool isM3u8 = contentType?.IndexOf("mpegurl", StringComparison.OrdinalIgnoreCase) >= 0
                              || opt.Url.EndsWith(".m3u8", StringComparison.OrdinalIgnoreCase)
                              || baseProbe.BodyStartsWithExtm3u;

            string? variantBody = null;

            if (isM3u8)
            {
                var vInfo = await ResolveVariantAsync(http, opt.Url, token);
                variantUrl = vInfo.VariantUrl ?? opt.Url;

                //停止検知
                stopResult = await CheckStoppedAsync(http, variantUrl, vInfo.TargetDuration > 0 ? vInfo.TargetDuration : 6.0, opt.IncludeParts, token);

                //最新セグメント URL 取得（Range／速度測定用）
                lastSegUrl = await TryGetLastSegmentUrlAsync(http, variantUrl, token) ?? opt.Url;

                //遅延（PROGRAM-DATE-TIME）
                (variantBody, _) = await GetStringAsync(http, variantUrl, token);
                latencySec = ComputeLatencySecFromPdt(variantBody);
            }

            var rangeUrl = lastSegUrl ?? opt.Url;
            rangeVerdict = await CheckRangeAsync(http, rangeUrl, token);

            var thruMulti = await MeasureThroughputMultiAsync(http, rangeUrl, Math.Max(64 * 1024, opt.RangeBytes), Math.Max(1, opt.Attempts), token);
            var speedVerdict = VerdictSpeed(ttfbMs, thruMulti.MedianMbps);

            //CORS（master／variant／segment の最弱値）
            var corsVerdMaster = await GetCorsVerdictAsync(http, opt.Url, token);
            var corsVerdVariant = !string.IsNullOrEmpty(variantUrl) ? await GetCorsVerdictAsync(http, variantUrl!, token) : "N/A";
            var corsVerdSeg = !string.IsNullOrEmpty(lastSegUrl) ? await GetCorsVerdictAsync(http, lastSegUrl!, token) : "N/A";
            corsVerdict = WorstVerdict(corsVerdMaster, corsVerdVariant, corsVerdSeg);

            ready = AggregateReady(stopResult, speedVerdict, corsVerdict, rangeVerdict, latencySec);

            //JSON を出力
            var json = new
            {
                url = opt.Url,
                status,
                contentType,
                ttfb_ms = ttfbMs,
                throughput_mbps_median = Math.Round(thruMulti.MedianMbps, 2),
                throughput_samples_mbps = thruMulti.Samples.Select(v => Math.Round(v, 2)).ToArray(),
                range_bytes = Math.Max(64 * 1024, opt.RangeBytes),
                attempts = Math.Max(1, opt.Attempts),
                stop = stopResult,
                range = rangeVerdict,
                cors = corsVerdict,
                latency_sec = latencySec >= 0 ? Math.Round(latencySec, 3) : -1,
                ready
            };
            try
            {
                var s = System.Text.Json.JsonSerializer.Serialize(json, new System.Text.Json.JsonSerializerOptions { WriteIndented = false });
                Console.WriteLine(s);
            }
            catch { }

            if (ready.StartsWith("NG", StringComparison.OrdinalIgnoreCase)) return 2;
            if (ready.StartsWith("WARN", StringComparison.OrdinalIgnoreCase)) return 1;
            return 0;
        }

        internal static string SerializeCliError(string message, string? type = null)
        {
            var payload = new Dictionary<string, string>
            {
                ["error"] = message ?? string.Empty
            };
            if (!string.IsNullOrWhiteSpace(type))
            {
                payload["type"] = type;
            }

            return JsonSerializer.Serialize(payload);
        }

        //データ型（DTO）
        private sealed class RunResult
        {
            public string Time { get; set; } = "";
            public string Url { get; set; } = "";
            public string Ready { get; set; } = "";
            public string LatencySec { get; set; } = "";
            public string TtfbMs { get; set; } = "";
            public string ThroughputMbps { get; set; } = "";
            public string Stop { get; set; } = "";
            public string Range { get; set; } = "";
        }

        private sealed class VariantRow
        {
            public string Bandwidth { get; set; } = "";
            public string Resolution { get; set; } = "";
            public string CODECS { get; set; } = "";
            public string Audio { get; set; } = "";
            public string Subs { get; set; } = "";
            public string Verdict { get; set; } = "";
        }

        private sealed class ContinuityRow
        {
            public int Index { get; set; }
            public string Uri { get; set; } = "";
            public string Dur { get; set; } = "";
            public string Flags { get; set; } = "";
            public string Note { get; set; } = "";
        }

        private sealed class HeaderRow
        {
            public string Name { get; set; } = "";
            public string Value { get; set; } = "";
        }

        private sealed class SegRec
        {
            public string Uri { get; set; } = "";
            public double Dur { get; set; }
            public List<string> Flags { get; set; } = new();
        }

        //設定読み込み 
        private static void LoadThresholds()
        {
            try
            {
                var exeDir = Path.GetDirectoryName(Application.ExecutablePath) ?? AppContext.BaseDirectory;
                var path = Path.Combine(exeDir, "hls_diag_settings.json");
                if (!System.IO.File.Exists(path)) return;
                var json = System.IO.File.ReadAllText(path, new UTF8Encoding(false));
                var opt = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    ReadCommentHandling = JsonCommentHandling.Skip,
                    AllowTrailingCommas = true
                };
                var t = JsonSerializer.Deserialize<Thresholds>(json, opt);
                if (t != null) TH = t; //既定値込みの新インスタンスにJSONで上書き
            }
            catch
            {
                    //失敗しても既定値で継続
            }
        }

        private sealed class Thresholds
        {
            public long TtfbWarnMs { get; set; } = 1000; //1.0s
            public long TtfbNgMs { get; set; } = 2000;  //2.0s
            public double ThruOkMbps { get; set; } = 5.0;
            public double ThruWarnMbps { get; set; } = 2.0;
            public double LatencyOkSec { get; set; } = 15.0;
            public double LatencyWarnSec { get; set; } = 25.0;
        }
    }
}
