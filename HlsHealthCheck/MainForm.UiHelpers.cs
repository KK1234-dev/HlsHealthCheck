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
        private string BuildHtmlReport()
        {
            string esc(string? s) => System.Net.WebUtility.HtmlEncode(s ?? "");
            string cls(string s)
            {
                var u = (s ?? "").Trim().ToUpperInvariant();
                if (u.StartsWith("OK")) return "ok";
                if (u.StartsWith("WARN")) return "warn";
                if (u.StartsWith("NG")) return "ng";
                if (u.StartsWith("N/A")) return "na";
                return "";
            }

            var sb = new StringBuilder();
            sb.AppendLine("<!doctype html><meta charset='utf-8'>");
            sb.AppendLine("<title>HLS 診断レポート</title>");
            sb.AppendLine(@"<style>
                body{font-family:Segoe UI,Meiryo,Arial,sans-serif;margin:16px;}
                h1{font-size:18px;margin:0 0 12px;}
                h2{font-size:16px;margin:18px 0 8px;}
                table{border-collapse:collapse;width:100%;font-size:13px;}
                th,td{border:1px solid #ddd;padding:6px 8px;vertical-align:top;}
                thead{background:#f5f5f5;}
                .badge{padding:2px 6px;border-radius:4px;display:inline-block;}
                .ok{background:#d2ffd2;}
                .warn{background:#fff5c8;}
                .ng{background:#ffdcdc;}
                .na{background:#eee;}
                pre{background:#f7f7f7;border:1px solid #eee;padding:8px;overflow:auto;}
                .kv td:first-child{width:160px;background:#fafafa;}
            </style>");

            sb.AppendLine("<h1>HLS 診断レポート</h1>");
            sb.AppendLine("<table class='kv'>");
            sb.AppendLine($"<tr><td>URL</td><td>{esc(richTextBox1.Text.Trim())}</td></tr>");
            sb.AppendLine($"<tr><td>時刻</td><td>{esc(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))}</td></tr>");
            sb.AppendLine("</table>");

            sb.AppendLine("<h2>概要</h2>");
            sb.AppendLine("<table class='kv'>");
            sb.AppendLine($"<tr><td>総合判定</td><td><span class='badge {cls(txtReady.Text)}'>{esc(txtReady.Text)}</span></td></tr>");
            sb.AppendLine($"<tr><td>遅延(推定)</td><td><span class='badge {cls(txtLatency.Text)}'>{esc(txtLatency.Text)}</span></td></tr>");
            sb.AppendLine($"<tr><td>停止</td><td><span class='badge {cls(textBox1.Text)}'>{esc(textBox1.Text)}</span></td></tr>");
            sb.AppendLine($"<tr><td>速度</td><td><span class='badge {cls(textBox2.Text)}'>{esc(textBox2.Text)}</span></td></tr>");
            sb.AppendLine($"<tr><td>CORS</td><td><span class='badge {cls(textBox3.Text)}'>{esc(textBox3.Text)}</span></td></tr>");
            sb.AppendLine($"<tr><td>Range</td><td><span class='badge {cls(textBox4.Text)}'>{esc(textBox4.Text)}</span></td></tr>");
            sb.AppendLine("</table>");

            if (gridVariants?.Rows?.Count > 0)
            {
                sb.AppendLine("<h2>ABRラダー</h2>");
                sb.AppendLine(BuildTableFromGrid(gridVariants));
            }
            if (gridContinuity?.Rows?.Count > 0)
            {
                sb.AppendLine("<h2>セグメントの連続性</h2>");
                sb.AppendLine(BuildTableFromGrid(gridContinuity));
            }
            if (gridHeaders?.Rows?.Count > 0)
            {
                sb.AppendLine("<h2>HTTPヘッダー</h2>");
                sb.AppendLine(BuildTableFromGrid(gridHeaders));
            }

            if (!string.IsNullOrWhiteSpace(textBox5.Text))
            {
                sb.AppendLine("<h2>詳細ログ</h2>");
                sb.AppendLine($"<pre>{esc(textBox5.Text)}</pre>");
            }

            return sb.ToString();
        }

        private static string BuildTableFromGrid(DataGridView grid)
        {
            string esc(string? s) => System.Net.WebUtility.HtmlEncode(s ?? "");
            var sb = new StringBuilder();
            sb.AppendLine("<table>");
            sb.AppendLine("<thead><tr>");
            foreach (DataGridViewColumn c in grid.Columns)
                sb.Append("<th>").Append(esc(c.HeaderText)).AppendLine("</th>");
            sb.AppendLine("</tr></thead><tbody>");
            foreach (DataGridViewRow r in grid.Rows)
            {
                if (r.IsNewRow) continue;
                sb.Append("<tr>");
                foreach (DataGridViewCell cell in r.Cells)
                    sb.Append("<td>").Append(esc(cell?.Value?.ToString())).Append("</td>");
                sb.AppendLine("</tr>");
            }
            sb.AppendLine("</tbody></table>");
            return sb.ToString();
        }

        //UIユーティリティ 
        private void ClearDetail() => textBox5.Text = "";

        private void AppendDetail(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return;
            textBox5.AppendText(line + Environment.NewLine);
        }

        private static void SetVerdictColor(System.Windows.Forms.TextBox tb, string verdict)
        {
            var v = (verdict ?? "").Trim().ToUpperInvariant();
            var c = SystemColors.Window;
            if (v.StartsWith("OK")) c = Color.FromArgb(210, 255, 210);
            else if (v.StartsWith("WARN")) c = Color.FromArgb(255, 245, 200);
            else if (v.StartsWith("NG")) c = Color.FromArgb(255, 220, 220);
            else if (v.StartsWith("N/A")) c = Color.FromArgb(235, 235, 235);
            tb.BackColor = c;
        }

        private void SetupGrids()
        {
            //ABRラダー（バリアント一覧）
            if (gridVariants != null)
            {
                gridVariants.AutoGenerateColumns = false;
                gridVariants.Columns.Clear();
                gridVariants.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Bandwidth", DataPropertyName = "Bandwidth" });
                gridVariants.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Resolution", DataPropertyName = "Resolution" });
                gridVariants.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "CODECS", DataPropertyName = "CODECS" });
                gridVariants.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "AudioGrp", DataPropertyName = "Audio" });
                gridVariants.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "SubGrp", DataPropertyName = "Subs" });
                gridVariants.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "判定", DataPropertyName = "Verdict" });
                gridVariants.DataSource = new BindingList<VariantRow>();
                gridVariants.ReadOnly = true;
                gridVariants.RowHeadersVisible = false;
                gridVariants.AllowUserToAddRows = false;
                gridVariants.AllowUserToDeleteRows = false;
                gridVariants.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }

            //セグメント連続性
            if (gridContinuity != null)
            {
                gridContinuity.AutoGenerateColumns = false;
                gridContinuity.Columns.Clear();
                gridContinuity.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "#", DataPropertyName = "Index", Width = 50 });
                gridContinuity.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "URI", DataPropertyName = "Uri" });
                gridContinuity.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Dur(s)", DataPropertyName = "Dur" });
                gridContinuity.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Flags", DataPropertyName = "Flags" });
                gridContinuity.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Note", DataPropertyName = "Note" });
                gridContinuity.DataSource = new BindingList<ContinuityRow>();
                gridContinuity.ReadOnly = true;
                gridContinuity.RowHeadersVisible = false;
                gridContinuity.AllowUserToAddRows = false;
                gridContinuity.AllowUserToDeleteRows = false;
                gridContinuity.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }

            //HTTP ヘッダ一覧
            if (gridHeaders != null)
            {
                gridHeaders.AutoGenerateColumns = false;
                gridHeaders.Columns.Clear();
                gridHeaders.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Name", DataPropertyName = "Name", Width = 200 });
                gridHeaders.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Value", DataPropertyName = "Value" });
                gridHeaders.DataSource = new BindingList<HeaderRow>();
                gridHeaders.ReadOnly = true;
                gridHeaders.RowHeadersVisible = false;
                gridHeaders.AllowUserToAddRows = false;
                gridHeaders.AllowUserToDeleteRows = false;
                gridHeaders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }

            //履歴一覧
            if (gridHistory != null)
            {
                gridHistory.AutoGenerateColumns = false;
                gridHistory.Columns.Clear();
                gridHistory.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Time", DataPropertyName = "Time" });
                gridHistory.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "URL", DataPropertyName = "Url" });
                gridHistory.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ready", DataPropertyName = "Ready" });
                gridHistory.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Latency(s)", DataPropertyName = "LatencySec" });
                gridHistory.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "TTFB(ms)", DataPropertyName = "TtfbMs" });
                gridHistory.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Throughput(Mbps)", DataPropertyName = "ThroughputMbps" });
                gridHistory.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "停止", DataPropertyName = "Stop" });
                gridHistory.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Range", DataPropertyName = "Range" });
                gridHistory.DataSource = _history;
                gridHistory.ReadOnly = true;
                gridHistory.RowHeadersVisible = false;
                gridHistory.AllowUserToAddRows = false;
                gridHistory.AllowUserToDeleteRows = false;
                gridHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                gridHistory.MultiSelect = false;
            }
        }

        //ABRラダー 
        private async Task FillVariantsGridAsync(string masterOrVariantBody, string baseUrl)
        {
            if (gridVariants == null) return;
            var rows = (BindingList<VariantRow>)gridVariants.DataSource!;
            rows.Clear();

            var lines = (masterOrVariantBody ?? "").Replace("\r", "").Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                var l = lines[i].Trim();
                if (l.StartsWith("#EXT-X-STREAM-INF", StringComparison.OrdinalIgnoreCase))
                {
                    string? url = (i + 1 < lines.Length) ? lines[i + 1].Trim() : null;
                    if (string.IsNullOrEmpty(url) || url.StartsWith("#")) continue;
                    var row = new VariantRow
                    {
                        Bandwidth = ExtractAttr(l, "BANDWIDTH"),
                        Resolution = ExtractAttr(l, "RESOLUTION"),
                        CODECS = ExtractAttr(l, "CODECS"),
                        Audio = ExtractAttr(l, "AUDIO"),
                        Subs = ExtractAttr(l, "SUBTITLES"),
                        Verdict = "OK"
                    };
                    //ざっくり判定：CODECS欠落/解像度欠落をWARN
                    if (string.IsNullOrWhiteSpace(row.CODECS) || string.IsNullOrWhiteSpace(row.Resolution))
                        row.Verdict = "WARN";

                    rows.Add(row);
                    i++; //次行はURLなのでスキップ（UI上には出さない）
                }
            }
            gridVariants.Refresh();
        }

        private static string ExtractAttr(string line, string key)
        {
            var m = Regex.Match(line, key + @"\s*=\s*(?:\""(.*?)\""|([^,]+))");
            if (!m.Success) return "";
            var s = m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value;
            return (s ?? "").Trim();
        }

        private void ClearVariantGrid()
        {
            if (gridVariants?.DataSource is BindingList<VariantRow> list) list.Clear();
        }

        //セグメントの連続性 
        private async Task FillContinuityGridAsync(string variantBody, double targetDur)
        {
            if (gridContinuity == null) return;
            var rows = (BindingList<ContinuityRow>)gridContinuity.DataSource!;
            rows.Clear();

            int depth = (int)(numContinuityDepth?.Value ?? 30);
            bool includeParts = chkIncludeParts?.Checked ?? false;

            var recs = ParseSegments(variantBody, includeParts);
            if (recs.Count == 0) { gridContinuity.Refresh(); return; }

            // 末尾から depth 件を抽出
            var take = recs.Skip(Math.Max(0, recs.Count - depth)).ToList();
            int idx = Math.Max(0, recs.Count - depth) + 1;
            foreach (var r in take)
            {
                var note = new StringBuilder();
                if (r.Dur > targetDur * 1.7 || r.Dur < Math.Max(0.2, targetDur * 0.5)) note.Append("TD逸脱 ");
                if (r.Flags.Contains("DISC")) note.Append("DISCONT ");

                rows.Add(new ContinuityRow
                {
                    Index = idx++,
                    Uri = r.Uri,
                    Dur = r.Dur.ToString("0.###", CultureInfo.InvariantCulture),
                    Flags = string.Join(",", r.Flags),
                    Note = note.ToString().Trim()
                });
            }
            gridContinuity.Refresh();
        }

        private static List<SegRec> ParseSegments(string body, bool includeParts)
        {
            var list = new List<SegRec>();
            if (string.IsNullOrEmpty(body)) return list;

            var lines = body.Replace("\r", "").Split('\n');
            double lastDur = 0;
            bool discontinuity = false;

            for (int i = 0; i < lines.Length; i++)
            {
                var l = lines[i].Trim();

                if (l.StartsWith("#EXT-X-DISCONTINUITY", StringComparison.OrdinalIgnoreCase))
                {
                    discontinuity = true;
                    continue;
                }

                if (l.StartsWith("#EXTINF:", StringComparison.OrdinalIgnoreCase))
                {
                    //#EXTINF:6.006,
                    var m = Regex.Match(l, @"#EXTINF\s*:\s*([0-9.]+)");
                    lastDur = m.Success ? double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) : 0;
                    //次行がURI
                    if (i + 1 < lines.Length)
                    {
                        var uri = lines[i + 1].Trim();
                        if (!uri.StartsWith("#"))
                        {
                            var flags = new List<string>();
                            if (discontinuity) { flags.Add("DISC"); discontinuity = false; }
                            list.Add(new SegRec { Uri = uri, Dur = lastDur, Flags = flags });
                            i++;
                        }
                    }
                    continue;
                }

                if (includeParts && l.StartsWith("#EXT-X-PART", StringComparison.OrdinalIgnoreCase))
                {
                    // 例: #EXT-X-PART:DURATION=0.333,URI="f_0001.m4s"
                    var dur = ExtractNumeric(l, "DURATION");
                    var uri = ExtractAttr(l, "URI");
                    if (!string.IsNullOrEmpty(uri))
                    {
                        list.Add(new SegRec { Uri = uri, Dur = dur, Flags = new List<string> { "PART" } });
                    }
                }
            }
            return list;

            static double ExtractNumeric(string line, string key)
            {
                var m = Regex.Match(line, key + @"\s*=\s*([0-9.]+)");
                return m.Success ? double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) : 0;
            }
        }

        private void ClearContinuityGrid()
        {
            if (gridContinuity?.DataSource is BindingList<ContinuityRow> list) list.Clear();
        }

        //遅延（PROGRAM-DATE-TIME） 
        private static double ComputeLatencySecFromPdt(string? variantBody)
        {
            if (string.IsNullOrEmpty(variantBody)) return -1;
            var lines = variantBody.Replace("\r", "").Split('\n');
            DateTimeOffset? last = null;

            foreach (var l in lines)
            {
                if (l.StartsWith("#EXT-X-PROGRAM-DATE-TIME", StringComparison.OrdinalIgnoreCase))
                {
                    var idx = l.IndexOf(':');
                    if (idx > 0)
                    {
                        var iso = l.Substring(idx + 1).Trim();
                        if (DateTimeOffset.TryParse(iso, null, DateTimeStyles.RoundtripKind, out var dto))
                            last = dto;
                    }
                }
            }
            if (last == null) return -1;
            var now = DateTimeOffset.UtcNow;
            var diff = now - last.Value.ToUniversalTime();
            return Math.Max(0, diff.TotalSeconds);
        }

        //ヘッダ一覧・プリフライト 
        private async Task FillHeadersGridAsync(HttpClient http, string url, CancellationToken token)
        {
            if (gridHeaders == null) return;
            var rows = (BindingList<HeaderRow>)gridHeaders.DataSource!;
            rows.Clear();

            var list = await FetchHeadersAsync(http, url, token);
            foreach (var kv in list)
            {
                rows.Add(new HeaderRow { Name = kv.Item1, Value = kv.Item2 });
            }
            gridHeaders.Refresh();
        }

        private static async Task<List<Tuple<string, string>>> FetchHeadersAsync(HttpClient http, string url, CancellationToken token)
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, url);
            req.Headers.TryAddWithoutValidation("Origin", "https://example.com");
            AddCustomHeaders(req);
            using var resp = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, token);
            var list = new List<Tuple<string, string>>();

            foreach (var h in resp.Headers)
                list.Add(Tuple.Create(h.Key, string.Join(", ", h.Value)));
            foreach (var h in resp.Content.Headers)
                list.Add(Tuple.Create(h.Key, string.Join(", ", h.Value)));
            return list;
        }

        //CORS 判定（単一点）: ACAO の有無だけを簡易評価し、OK/WARN を返す 
        private static async Task<string> GetCorsVerdictAsync(HttpClient http, string url, CancellationToken token)
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, url);
            req.Headers.TryAddWithoutValidation("Origin", "https://example.com");
            AddCustomHeaders(req);
            try
            {
                using var resp = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, token);
                string allowOrigin = resp.Headers.TryGetValues("Access-Control-Allow-Origin", out var vals)
                    ? (vals.FirstOrDefault() ?? "")
                    : "";
                if (string.IsNullOrWhiteSpace(allowOrigin))
                    return "WARN（Access-Control-Allow-Origin 無し）";
                return $"OK（ACAO={allowOrigin})";
            }
            catch (Exception ex)
            {
                //通信失敗はブラウザ視点でも利用不能に近いので WARN 扱い（NG を導入する場合はここで昇格）
                return $"WARN（{ex.GetType().Name}）";
            }
        }

        //最弱値を採用（NG > WARN > OK）。代表文字列をそのまま返す 
        private static string WorstVerdict(params string[] verdicts)
        {
            string? pick = verdicts.FirstOrDefault(v => (v ?? "").Trim().StartsWith("NG", StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrEmpty(pick)) return pick!;
            pick = verdicts.FirstOrDefault(v => (v ?? "").Trim().StartsWith("WARN", StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrEmpty(pick)) return pick!;
            pick = verdicts.FirstOrDefault(v => (v ?? "").Trim().StartsWith("OK", StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrEmpty(pick)) return pick!;
            return "N/A";
        }

        private static string BuildHistoryJson(List<RunResult> list)
        {
            //最低限エスケープ
            string Esc(string s) => s?.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r") ?? "";
            var sb = new StringBuilder();
            sb.Append('[');
            for (int i = 0; i < list.Count; i++)
            {
                var r = list[i];
                if (i > 0) sb.Append(',');
                sb.Append('{')
                  .Append($"\"time\":\"{Esc(r.Time)}\",")
                  .Append($"\"url\":\"{Esc(r.Url)}\",")
                  .Append($"\"ready\":\"{Esc(r.Ready)}\",")
                  .Append($"\"latencySec\":\"{Esc(r.LatencySec)}\",")
                  .Append($"\"ttfbMs\":\"{Esc(r.TtfbMs)}\",")
                  .Append($"\"throughputMbps\":\"{Esc(r.ThroughputMbps)}\",")
                  .Append($"\"stop\":\"{Esc(r.Stop)}\",")
                  .Append($"\"range\":\"{Esc(r.Range)}\"")
                  .Append('}');
            }
            sb.Append(']');
            return sb.ToString();
        }
    }
}
