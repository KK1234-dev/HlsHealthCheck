 # HLS 診断ツール（WinForms / .NET 8）
 HLS (M3U8) の簡易ヘルスチェックツール。
 **停止判定 / TTFB / スループット / CORS / Range / ABRラダー / セグメント連続性 / PDT遅延**を1画面で確認できます。

 放送/配信現場の一次切り分けを想定したHLSヘルスチェック。GUIで即時確認／CLIで監視自動化。
 TTFB/スループット/停止判定/CORS/Range/推定遅延を1本で評価し、HTMLレポートと履歴JSONで共有・再現を支援。
  
 <p align="center">
  <img src="hlsdiag-01-overview.png" width="980" alt="HLS診断ツール：概要タブ（総合判定/遅延/速度/CORS/Range）">
</p>

<details>
<summary>画面詳細（ABRラダー / セグメント連続性 / HTTPヘッダー / 履歴）</summary>

<img src="hlsdiag-02-abr.png" width="980" alt="ABRラダー（Bandwidth/Resolution/CODECS）">
<img src="hlsdiag-03-continuity.png" width="980" alt="セグメント連続性（直近N本/LL-HLS PART）">
<img src="hlsdiag-04-headers.png" width="980" alt="HTTPヘッダー（プリフライト/GET）">
<img src="hlsdiag-05-history.png" width="980" alt="履歴（TTFB/Throughput/停止/Range）">
</details>

 
 
 
## 主要機能
- **停止判定**：TargetDuration相当の時間（PART有効時は目安 Td/2・最短2秒）だけ待機し、最新セグメント（LL-HLS時はPARTも含む）の更新有無を確認（VODは自動スキップ）
- **速度**：TTFB（先頭1バイト到達）＋ 1MB Range の実測Throughputで複合判定
- **CORS / Range**：`Access-Control-Allow-Origin` と 206/200/416 応答を確認。**プリフライト（OPTIONS）**もUIから実行
- **Rangeフォールバック**：`Accept-Ranges: bytes` / `Content-Range` を補助的に見て、200/416応答でも WARN/NG を出し分け
- **ABRラダー**：`#EXT-X-STREAM-INF` から Bandwidth / Resolution / CODECS / Audio / Subs を一覧化
- **セグメント連続性**：末尾N件のセグメント長・DISCONT・PARTを表示、TargetDuration逸脱を注記
- **遅延（推定）**：`#EXT-X-PROGRAM-DATE-TIME` と現在時刻の差でライブ遅延を概算
- **任意ヘッダー**：`Authorization` / `Referer` / `Cookie` を全HTTPに付与（トークン/リファラ必須配信で有効）
- **レポート保存**：**全タブ**（概要・バリアント・セグメント連続性・HTTPヘッダー・詳細ログ）を1つの**HTML**に出力（Shift+保存で自動オープン）

 
 ## 動作環境
 **Windows 10/11**
 **Visual Studio 2022**（.NET Desktop workload）または **.NET SDK 8.0**
 
 > VS2019は非対応。.NET 8 の WinForms を使用しています。
 
 ## ダウンロード
- **Windows (self-contained / single-file)**  
  ランタイム不要。ZIP(HlsHealthCheck-v1.0.0-win-x64.zip)を展開して `HlsHealthCheck.exe` を実行
  
 ## ビルド手順
 ### Visual Studio 2022
 1. このリポジトリをクローン
 2. ソリューションを開き、構成 **Debug / Any CPU** で **F5**（または Ctrl+F5）


## CLIモード（監視 / バッチでの自動判定向け）

GUIの代わりに **コマンドライン** で実行できます。CI/CD・常駐監視・バッチ実行にそのまま使えます。

### 使い方


HlsHealthCheck.exe --cli --url=<m3u8 URL> [--ua=<UA>]
                   [--auth="Bearer xxx"] [--referer=<url>|--ref=<url>] [--cookie="k=v; ..."]
                   [--bytes=1048576] [-n=3] [--parts]


**主なオプション**

 `--url` / `-u`：診断対象の m3u8（必須）
 `--ua`：User-Agent 文字列（既定: `StreamingDiag/1.0`）
 `--auth`：`Authorization` ヘッダの生値（例: `Bearer ...`）
 `--referer` / `--ref`：`Referer` ヘッダ
 `--cookie`：`Cookie` ヘッダ
 `--bytes` / `--rangebytes`：スループット計測で取得する Range サイズ（既定 1MB、最小 64KB）
 `-n` / `--attempts`：スループットの試行回数（1〜10、既定 3）
 `--parts`：LL-HLS の `#EXT-X-PART` も監視に含めて停止判定

### 終了コード

 `0`：**OK（READY）**
 `1`：**WARN（CHECK）**
 `2`：**NG（NOT READY）**
 `3`：**エラー**（引数不備や例外時）

### 出力（標準出力の JSON）

1回の実行につき **1行のJSON** を出力します。監視や集計にそのまま利用できます。

json
{"url":"https://devstreaming-cdn.apple.com/videos/streaming/examples/bipbop_4x3/bipbop_4x3_variant.m3u8",
 "status":200,
 "contentType":"application/vnd.apple.mpegurl",
 "ttfb_ms":183,
 "throughput_mbps_median":12.7,
 "throughput_samples_mbps":[12.1,12.7,12.6],
 "range_bytes":1048576,
 "attempts":3,
 "stop":"OK（更新確認：SEG更新／Td=6s）",
 "range":"OK（206応答）",
 "cors":"OK（ACAO=＊）",
 "latency_sec":8.4,
 "ready":"OK（READY）"}


> 例：  
> `HlsHealthCheck.exe --cli --url=https://devstreaming-cdn.apple.com/videos/streaming/examples/bipbop_4x3/bipbop_4x3_variant.m3u8 --bytes=1048576 -n=3 --parts`


## しきい値の外部設定（任意）

`HlsHealthCheck.exe` と **同じフォルダ** に `hls_diag_settings.json` がある場合、TTFB/スループット/遅延の判定しきい値を外部から上書きできます（無い場合は既定値を使用）。

**既定値（内蔵）**：  
`TtfbWarnMs=1000, TtfbNgMs=2000, ThruOkMbps=5.0, ThruWarnMbps=2.0, LatencyOkSec=15, LatencyWarnSec=25`

**JSON 例**

json
{
  "TtfbWarnMs": 800,
  "TtfbNgMs": 1500,
  "ThruOkMbps": 8.0,
  "ThruWarnMbps": 3.0,
  "LatencyOkSec": 12.0,
  "LatencyWarnSec": 20.0
}


**項目の意味**

 `TtfbWarnMs` / `TtfbNgMs` … TTFB の WARN/NG 閾値（ミリ秒）
 `ThruOkMbps` / `ThruWarnMbps` … スループットの OK/WARN 閾値（Mbps）
 `LatencyOkSec` / `LatencyWarnSec` … `PROGRAM-DATE-TIME` を用いた遅延の OK/WARN 閾値（秒）

※ キー名の大文字小文字は無視され、コメント/末尾カンマも許容されます。

## ライセンス
MIT © 2025 Keisuke Katahira

