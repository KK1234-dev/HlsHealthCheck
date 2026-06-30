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
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
//using static System.Net.WebRequestMethods;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HlsHealthCheck
{
    public partial class MainForm : Form
    {
        //実行状態 
        private CancellationTokenSource? _cts;
        private bool _isRunning;
        //履歴（UIバインド用）
        private readonly BindingList<RunResult> _history = new();

        //UAプリセット
        private readonly Dictionary<string, string> _uaPresets = new Dictionary<string, string>
        {
            {"Chrome (Windows)", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0 Safari/537.36"},
            {"Safari (iOS 17)", "Mozilla/5.0 (iPhone; CPU iPhone OS 17_0 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.0 Mobile/15E148 Safari/604.1"},
            {"Safari (macOS)", "Mozilla/5.0 (Macintosh; Intel Mac OS X 14_0) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.0 Safari/605.1.15"},
            {"Android WebView", "Mozilla/5.0 (Linux; Android 13; Pixel 6) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/124.0 Mobile Safari/537.36"},
            {"Generic (StreamingDiag)", "StreamingDiag/1.0"}
        };

        public MainForm()
        {
            InitializeComponent();

            //DPIごとの自動スケーリングを有効化
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new SizeF(96f, 96f);

            //設定ロード（存在しなければ既定値のまま）
            LoadThresholds();

            //UI初期化 
            button1.Text = "診断";
            foreach (var tb in new[] { textBox1, textBox2, textBox3, textBox4 })
            {
                tb.ReadOnly = true;
                tb.BorderStyle = BorderStyle.FixedSingle;
            }
            if (txtAuth != null) txtAuth.UseSystemPasswordChar = true;
            if (txtCookie != null) txtCookie.UseSystemPasswordChar = true;
            richTextBox1.Text = "https://devstreaming-cdn.apple.com/videos/streaming/examples/bipbop_4x3/bipbop_4x3_variant.m3u8";

            //進行バー・プロファイル
            if (pbRunning != null) pbRunning.Visible = false;
            if (pbRunning != null)
            {
                pbRunning.Style = ProgressBarStyle.Marquee;
                pbRunning.MarqueeAnimationSpeed = 30;
            }

            //UAプリセット
            if (cmbUserAgent != null)
            {
                cmbUserAgent.Items.Clear();
                foreach (var k in _uaPresets.Keys) cmbUserAgent.Items.Add(k);
                cmbUserAgent.SelectedIndex = 0;
            }

            //Grid 準備
            SetupGrids();
            
            //イベント紐付け（Designerを触らなくてOK）
            if (btnPreflight != null) btnPreflight.Click += btnPreflight_Click;
            if (btnRerun != null) btnRerun.Click += btnRerun_Click;
            if (btnExport != null) btnExport.Click += btnExport_Click;
            if (btnReport != null) btnReport.Click += btnReport_Click;
            if (gridHistory != null) gridHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            
            var lblReady = this.Controls.Find("labelReady", true).FirstOrDefault() as Label;
                        if (lblReady != null) lblReady.Text = "総合判定";
            var lblCORS = this.Controls.Find("labelCORS", true).FirstOrDefault() as Label;
                        if (lblCORS != null) lblCORS.Text = "CORS";
            var lblRange = this.Controls.Find("labelRange", true).FirstOrDefault() as Label;
                        if (lblRange != null) lblRange.Text = "Range";
                        //ボタンとウィンドウタイトル
                        if (button2 != null) button2.Text = "結果をコピー";
            this.Text = "HLS診断ツール";
                    }

        //レポート(HTMLで出力する) 
        private void btnReport_Click(object? sender, EventArgs e)
        {
            try
            {
                using var sfd = new SaveFileDialog
                {
                    Title = "診断レポートを保存",
                    Filter = "HTML files (*.html)|*.html|All files (*.*)|*.*",
                    FileName = "hls_diag_report.html"
                };
                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                var html = BuildHtmlReport();
                System.IO.File.WriteAllText(sfd.FileName, html, new UTF8Encoding(false));
                AppendDetail($"[REPORT] {sfd.FileName}");
                //Shift押下して保存で保存後ブラウザでHTMLを開く機能
                if ((ModifierKeys & Keys.Shift) != 0)
                {
                try { Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true }); } catch { }
                }
            }
            catch (Exception ex)
            {
                AppendDetail($"[REPORT][ERROR] {ex.GetType().Name}: {ex.Message}");
            }
        }

        //ボタン系の処理
        private async void button1_Click(object sender, EventArgs e)
        {
            //停止要求
            if (_isRunning)
            {
                button1.Enabled = false;
                _cts?.Cancel();
                return;
            }

            var url = richTextBox1.Text.Trim();
            if (string.IsNullOrEmpty(url)) { MessageBox.Show("URLを入力してください"); return; }

            //任意ヘッダを確定（診断開始時の値を全HTTPへ反映）
            S_AUTH = txtAuth?.Text?.Trim() ?? "";
            S_REFERER = txtReferer?.Text?.Trim() ?? "";
            S_COOKIE = txtCookie?.Text?.Trim() ?? "";

            _isRunning = true;
            _cts?.Dispose();
            _cts = new CancellationTokenSource();
            var token = _cts.Token;

            button1.Text = "停止";
            if (pbRunning != null) pbRunning.Visible = true;
            richTextBox1.ReadOnly = true;

            //表示初期化
            textBox1.Text = "診断中…"; textBox2.Text = ""; textBox3.Text = ""; textBox4.Text = "";
            foreach (var tb in new[] { textBox1, textBox2, textBox3, textBox4 })
                tb.BackColor = SystemColors.Window;
            txtReady.Text = ""; txtLatency.Text = "";
            ClearDetail();

            try
            {
                using var handler = new HttpClientHandler
                {
                    AllowAutoRedirect = true,
                    AutomaticDecompression = System.Net.DecompressionMethods.GZip
                        | System.Net.DecompressionMethods.Deflate
                        | System.Net.DecompressionMethods.Brotli
                };
                using var http = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(15) };

                //UA設定（TryAddWithoutValidationで任意文字列OKにする）
                var ua = GetSelectedUA();
                http.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", ua);

                //基本プローブ（TTFB, ContentType, ACAO, #EXTM3U先頭判定） 
                var baseProbe = await ProbeHeadersAndTtfbAsync(http, url, token);
                var status = baseProbe.Status;
                var ttfbMs = baseProbe.TtfbMs;
                var contentType = baseProbe.ContentType ?? "";
                AppendDetail($"[BASE] url={url}, status={status}, ttfb={ttfbMs}ms, content-type={contentType}");

                //HLS 判定 → 停止検知・ABR一覧・連続性・遅延 
                string stopResult = "N/A（HLSでないため対象外）";
                string? variantUrl = null;
                string? lastSegUrl = null;
                double targetDur = 6.0;
                double latencySec = -1;
                string? masterBody = null;
                string? variantBody = null;

                bool isM3u8 = contentType.Contains("application/vnd.apple.mpegurl", StringComparison.OrdinalIgnoreCase)
                              || contentType.Contains("application/x-mpegurl", StringComparison.OrdinalIgnoreCase)
                              || url.EndsWith(".m3u8", StringComparison.OrdinalIgnoreCase)
                              || baseProbe.BodyStartsWithExtm3u;

                if (isM3u8)
                {
                    AppendDetail("[HLS] m3u8 detected");

                    //マスター本文（ABR用）
                    (masterBody, _) = await GetStringAsync(http, url, token);

                    var vInfo = await ResolveVariantAsync(http, url, token);
                    variantUrl = vInfo.VariantUrl ?? url;
                    targetDur = vInfo.TargetDuration > 0 ? vInfo.TargetDuration : 6.0;
                    AppendDetail($"[HLS] variant={variantUrl}, Td={targetDur:F0}s");

                    //末尾更新=停止検知
                    //PARTを見るかどうかは「連続性」タブのチェックに追随
                    bool partAware = chkIncludeParts?.Checked ?? false;
                    stopResult = await CheckStoppedAsync(http, variantUrl, targetDur, partAware, token);
                    AppendDetail($"[STOP] {stopResult}");

                    //最新セグメントURL（Range/速度用）
                    lastSegUrl = await TryGetLastSegmentUrlAsync(http, variantUrl, token) ?? url;
                    if (!string.IsNullOrEmpty(lastSegUrl)) AppendDetail($"[HLS] last-seg={lastSegUrl}");

                    //連続性・遅延のためバリアント本文
                    (variantBody, _) = await GetStringAsync(http, variantUrl, token);

                    //ABRラダー
                    await FillVariantsGridAsync(masterBody ?? variantBody ?? "", url);

                    //連続性
                    await FillContinuityGridAsync(variantBody ?? "", targetDur);

                    //遅延（PROGRAM-DATE-TIME）
                    latencySec = ComputeLatencySecFromPdt(variantBody);
                    if (latencySec >= 0)
                    {
                        txtLatency.Text = $"{latencySec:F1}s";
                        SetVerdictColor(txtLatency, VerdictByLatency(latencySec));
                    }
                    else
                    {
                        txtLatency.Text = "N/A";
                        txtLatency.BackColor = Color.FromArgb(235, 235, 235);
                    }
                }
                else
                {
                    AppendDetail("[HLS] not m3u8 (skip STOP/ABR/CONTINUITY/LATENCY)");
                    //タブの表は空にしておく
                    ClearVariantGrid();
                    ClearContinuityGrid();
                    txtLatency.Text = "N/A";
                    txtLatency.BackColor = Color.FromArgb(235, 235, 235);
                }

                //Range 対応 
                var rangeUrl = lastSegUrl ?? url;
                var rangeVerdict = await CheckRangeAsync(http, rangeUrl, token);
                AppendDetail($"[RANGE] url={rangeUrl} -> {rangeVerdict}");

                // 速度（スループット）
                int sizeKb = (int)(numThruSizeKB?.Value ?? 1024);
                int attempts = (int)(numThruAttempts?.Value ?? 1);
                int sizeBytes = Math.Max(64 * 1024, sizeKb * 1024);
                var thruMulti = await MeasureThroughputMultiAsync(http, rangeUrl, sizeBytes, attempts, token);
                var thru = (Mbps: thruMulti.MedianMbps, Bytes: thruMulti.Bytes, Ms: thruMulti.Ms);
                string speedVerdict = VerdictSpeed(ttfbMs, thru.Mbps);
                AppendDetail($"[SPEED] TTFB={ttfbMs}ms, Throughput(median)={thru.Mbps:F1}Mbps, size={sizeBytes / 1024}KB, attempts={attempts} -> samples=[{string.Join(",", thruMulti.Samples.Select(v => v.ToString("F1", CultureInfo.InvariantCulture)))}] ({thru.Bytes}B/{thru.Ms}ms last)");

                //CORS (master/variant/segment の最弱値) 
                var corsVerdMaster = await GetCorsVerdictAsync(http, url, token);
                var corsVerdVariant = !string.IsNullOrEmpty(variantUrl) ? await GetCorsVerdictAsync(http, variantUrl!, token) : "N/A";
                var corsVerdSeg = !string.IsNullOrEmpty(lastSegUrl) ? await GetCorsVerdictAsync(http, lastSegUrl!, token) : "N/A";
                var corsVerdict = WorstVerdict(corsVerdMaster, corsVerdVariant, corsVerdSeg);
                AppendDetail($"[CORS] master={corsVerdMaster}, variant={corsVerdVariant}, segment={corsVerdSeg} -> {corsVerdict}");

                //ヘッダタブ（一覧） 
                await FillHeadersGridAsync(http, rangeUrl, token);

                //表示（概要） 
                textBox1.Text = stopResult;                                //停止検知
                textBox2.Text = $"{speedVerdict}（TTFB={ttfbMs}ms／Throughput(median)={thru.Mbps:F1}Mbps／{attempts}回・{sizeBytes / 1024}KB）";
                textBox3.Text = corsVerdict;                               //CORS (最弱値)
                textBox4.Text = rangeVerdict;                              //Range
                SetVerdictColor(textBox1, stopResult);
                SetVerdictColor(textBox2, speedVerdict);
                SetVerdictColor(textBox3, corsVerdict);
                SetVerdictColor(textBox4, rangeVerdict);

                //READY集約（OK/WARN/NG）→ txtReady 
                var ready = AggregateReady(stopResult, speedVerdict, corsVerdict, rangeVerdict, latencySec);
                txtReady.Text = ready;
                SetVerdictColor(txtReady, ready);

                //履歴へ追加 
                _history.Add(new RunResult
                {
                    Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    Url = url,
                    Ready = ready,
                    LatencySec = latencySec >= 0 ? latencySec.ToString("F1", CultureInfo.InvariantCulture) : "N/A",
                    TtfbMs = ttfbMs.ToString(CultureInfo.InvariantCulture),
                    ThroughputMbps = thru.Mbps.ToString("F1", CultureInfo.InvariantCulture),
                    Stop = stopResult,
                    Range = rangeVerdict
                });
            }
            catch (OperationCanceledException)
            {
                textBox1.Text = "中止";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                AppendDetail("[CANCELLED] ユーザーが停止しました。");
            }
            catch (Exception ex)
            {
                textBox1.Text = "エラー";
                textBox2.Text = ex.Message;
                textBox3.Text = "";
                textBox4.Text = "";
                AppendDetail($"[ERROR] {ex.GetType().Name}: {ex.Message}");
            }
            finally
            {
                richTextBox1.ReadOnly = false;
                _isRunning = false;
                _cts?.Dispose();
                _cts = null;
                button1.Text = "診断";
                button1.Enabled = true;
                if (pbRunning != null) pbRunning.Visible = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //既存のコピー処理を呼び出し
            buttonCopy_Click(sender, e);
        }

        //結果＋詳細をクリップボードにコピー
        private void buttonCopy_Click(object? sender, EventArgs e)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"URL: {richTextBox1.Text.Trim()}");
            sb.AppendLine($"READY: {txtReady.Text}");
            sb.AppendLine($"遅延(推定): {txtLatency.Text}");
            sb.AppendLine($"停止: {textBox1.Text}");
            sb.AppendLine($"速度: {textBox2.Text}");
            sb.AppendLine($"CORS: {textBox3.Text}");
            sb.AppendLine($"Range: {textBox4.Text}");
            sb.AppendLine("-- details --");
            sb.Append(textBox5.Text);
            try { Clipboard.SetText(sb.ToString()); } catch { }
        }

        //READY 集約 
        private static string AggregateReady(string stop, string speed, string cors, string range, double latencySec)
        {
            //遅延判定を先に計算
            string latVerdict = VerdictByLatency(latencySec);
                        //NG が一つでもあれば NG
                        if (StartsWith(stop, "NG") || StartsWith(speed, "NG") || StartsWith(cors, "NG") || StartsWith(range, "NG")
                            || StartsWith(latVerdict, "NG"))
                                return "NG（NOT READY）";

            //WARNがあれば WARN
            if (StartsWith(stop, "WARN") || StartsWith(speed, "WARN") || StartsWith(cors, "WARN") || StartsWith(range, "WARN") || StartsWith(latVerdict, "WARN"))
                return "WARN（CHECK）";

            return "OK（READY）";

            static bool StartsWith(string s, string head) => (s ?? "").Trim().ToUpperInvariant().StartsWith(head);
        }

        private static string VerdictByLatency(double latencySec)
        {
            if (latencySec < 0) return "N/A";
            if (latencySec <= TH.LatencyOkSec) return "OK";
            if (latencySec <= TH.LatencyWarnSec) return "WARN";
            return "NG";
        }

        //速度総合判定（TTFB と Throughput を統合）
        //OK/WARN/NG の 3 値で返す
        private static string VerdictSpeed(long ttfbMs, double mbps)
        {
            string v1 = ttfbMs < TH.TtfbWarnMs ? "OK"
                     : (ttfbMs < TH.TtfbNgMs ? "WARN" : "NG");
            string v2 = mbps >= TH.ThruOkMbps ? "OK"
                     : (mbps >= TH.ThruWarnMbps ? "WARN" : "NG");

            if (v1 == "NG" || v2 == "NG") return "NG";
            if (v1 == "WARN" || v2 == "WARN") return "WARN";
            return "OK";
        }

        private string GetSelectedUA()
        {
            var key = (cmbUserAgent?.SelectedItem as string) ?? _uaPresets.Keys.First();
            if (_uaPresets.TryGetValue(key, out var ua)) return ua;
            return _uaPresets.Values.First();
        }

        private async void btnPreflight_Click(object? sender, EventArgs e)
        {
            var url = richTextBox1.Text.Trim();
            if (string.IsNullOrEmpty(url)) return;

            try
            {
                //最新の任意ヘッダ値を反映
                S_AUTH = txtAuth?.Text?.Trim() ?? "";
                S_REFERER = txtReferer?.Text?.Trim() ?? "";
                S_COOKIE = txtCookie?.Text?.Trim() ?? "";

                using var http = new HttpClient(new HttpClientHandler
                {
                    AllowAutoRedirect = true,
                    AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate
                })
                { Timeout = TimeSpan.FromSeconds(10) };

                http.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", GetSelectedUA());

                using var req = new HttpRequestMessage(HttpMethod.Options, url);
                req.Headers.TryAddWithoutValidation("Origin", "https://example.com");
                req.Headers.TryAddWithoutValidation("Access-Control-Request-Method", "GET");
                req.Headers.TryAddWithoutValidation("Access-Control-Request-Headers", "Range");
                AddCustomHeaders(req);

                using var resp = await http.SendAsync(req);
                AppendDetail($"[PREFLIGHT] HTTP {(int)resp.StatusCode}");
                var rows = (BindingList<HeaderRow>)gridHeaders.DataSource!;
                rows.Clear();
                foreach (var h in resp.Headers)
                    rows.Add(new HeaderRow { Name = h.Key, Value = string.Join(", ", h.Value) });
                foreach (var h in resp.Content.Headers)
                    rows.Add(new HeaderRow { Name = h.Key, Value = string.Join(", ", h.Value) });
                gridHeaders.Refresh();
            }
            catch (Exception ex)
            {
                AppendDetail($"[PREFLIGHT][ERROR] {ex.GetType().Name}: {ex.Message}");
            }
        }

        //履歴：再実行／エクスポート 
        private void btnRerun_Click(object? sender, EventArgs e)
        {
            if (gridHistory?.CurrentRow?.DataBoundItem is RunResult r)
            {
                richTextBox1.Text = r.Url;
                //再実行
                button1_Click(sender!, EventArgs.Empty);
            }
        }

        private void btnExport_Click(object? sender, EventArgs e)
        {
            try
            {
                using var sfd = new SaveFileDialog
                {
                    Title = "履歴をJSONで保存",
                    Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                    FileName = "hls_diag_history.json"
                };
                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                var json = BuildHistoryJson(_history.ToList());
                System.IO.File.WriteAllText(sfd.FileName, json, new UTF8Encoding(false));
                AppendDetail($"[EXPORT] {sfd.FileName}");
            }
            catch (Exception ex)
            {
                AppendDetail($"[EXPORT][ERROR] {ex.GetType().Name}: {ex.Message}");
            }
        }
        //空のイベント(一応保持)
        private void richTextBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
    }
}
