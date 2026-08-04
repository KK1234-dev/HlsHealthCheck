# HLS Health Check

[![Build and tests](https://github.com/KK1234-dev/HlsHealthCheck/actions/workflows/build.yml/badge.svg)](https://github.com/KK1234-dev/HlsHealthCheck/actions/workflows/build.yml)

HLS（M3U8）配信の状態を、Windows GUIとCLIの両方から確認する診断ツールです。放送・配信運用における一次切り分けを想定し、停止判定、応答性能、配信設定、ABR構成、セグメント連続性、推定遅延を一つの画面に集約します。

<p align="center">
  <img src="hlsdiag-01-overview.png" width="980" alt="HLS Health Checkの概要画面。総合判定、停止検知、速度、CORS、Range、推定遅延を表示">
</p>

<details>
<summary>画面詳細（ABRラダー／セグメント連続性／HTTPヘッダー／履歴）</summary>

<img src="hlsdiag-02-abr.png" width="980" alt="ABRラダー画面。Bandwidth、Resolution、CODECSを一覧表示">
<img src="hlsdiag-03-continuity.png" width="980" alt="セグメント連続性画面。直近セグメントの長さとフラグを一覧表示">
<img src="hlsdiag-04-headers.png" width="980" alt="HTTPヘッダー画面。任意ヘッダー、速度計測条件、レスポンスヘッダーを表示">
<img src="hlsdiag-05-history.png" width="980" alt="履歴画面。診断ごとの判定、遅延、TTFB、スループットを一覧表示">

</details>

## できること

- ライブプレイリストの末尾セグメントを再取得し、更新停止を検知
- LL-HLSの `#EXT-X-PART` を含めた更新確認
- VOD（`#EXT-X-ENDLIST` または `PLAYLIST-TYPE:VOD`）の停止判定を自動スキップ
- 先頭1バイト到達までのTTFBと、複数回のRange取得によるスループット中央値を計測
- `Access-Control-Allow-Origin` とOPTIONSプリフライトを確認
- HTTP 206／200／416と `Accept-Ranges`／`Content-Range` を組み合わせてRange対応を判定
- `#EXT-X-STREAM-INF` からABRラダーを抽出し、Bandwidth、Resolution、CODECS、Audio、Subtitlesを表示
- `#EXTINF`、`#EXT-X-DISCONTINUITY`、`#EXT-X-PART` を解析し、直近セグメントの連続性を表示
- `#EXT-X-PROGRAM-DATE-TIME` からライブ遅延を推定
- Authorization、Referer、Cookie、User-Agentを診断リクエストへ付与
- 診断結果をHTMLレポート、実行履歴をJSONとして保存
- CLIの1行JSONと終了コードにより、スクリプトや監視処理へ組み込み

## 技術的なポイント

- `HttpCompletionOption.ResponseHeadersRead` とストリームの先頭読み込みにより、レスポンス全体の受信時間とTTFBを分離
- マスタープレイリストでは最大Bandwidthのバリアントを選択し、クエリ付き・拡張子なしのURIにも対応
- メディアセグメントは拡張子に依存せず `#EXTINF` とURI行の関係から抽出
- スループットは指定回数の計測値から中央値を採用し、一時的な揺らぎの影響を抑制
- GUI処理はキャンセル可能な非同期HTTP処理として実装
- 判定しきい値を外部JSONで調整でき、配信環境ごとの運用基準に対応

## 動作環境

- Windows 10／11
- Visual Studio 2022（.NET Desktop Development）または .NET SDK 8.0

.NET 8のWindows Formsを使用しているため、Visual Studio 2019には対応していません。

## Windowsパッケージ

GitHub Actionsは、mainへのpushとPull Requestごとに最新ソースをReleaseビルドし、`HlsHealthCheck-win-x64` Artifactを生成します。Artifact内のZIPを展開して `HlsHealthCheck.exe` を実行してください。自己完結型のため、.NETランタイムを別途導入する必要はありません。

パッケージは同じワークフロー内で回帰テストに合格したソースから生成され、PDBを含みません。

## ソースからのビルド

```powershell
git clone https://github.com/KK1234-dev/HlsHealthCheck.git
cd HlsHealthCheck
dotnet restore
dotnet build --configuration Release --no-restore
```

Visual Studio 2022では `HlsHealthCheck.sln` を開き、`HlsHealthCheck` をスタートアッププロジェクトに指定して実行できます。

## GUIの使い方

1. 診断対象のM3U8 URLを入力します。
2. 必要に応じてHTTPヘッダータブでUser-Agentや認証ヘッダー、計測サイズ、試行回数を設定します。
3. 「診断」を選択します。
4. 概要、ABRラダー、セグメント連続性、HTTPヘッダー、履歴の各タブで結果を確認します。
5. 「レポート保存」でHTMLを保存できます。Shiftキーを押しながら保存すると、保存後にブラウザーで開きます。

## CLIモード

### 実行形式

```text
HlsHealthCheck.exe --cli --url=<m3u8 URL> [--ua=<UA>]
                   [--auth="Bearer xxx"] [--referer=<URL>|--ref=<URL>]
                   [--cookie="k=v; ..."] [--bytes=1048576]
                   [-n=3] [--parts]
```

### オプション

| オプション | 内容 |
| --- | --- |
| `--url` / `-u` | 診断対象のM3U8 URL（必須） |
| `--ua` | User-Agent。既定値は `StreamingDiag/1.0` |
| `--auth` | Authorizationヘッダーの値 |
| `--referer` / `--ref` | Refererヘッダーの値 |
| `--cookie` | Cookieヘッダーの値 |
| `--bytes` / `--rangebytes` | スループット計測の取得サイズ。既定1 MiB、最小64 KiB |
| `-n` / `--attempts` | スループットの試行回数。1～10、既定3 |
| `--parts` | LL-HLSのPARTを停止判定に含める |

### 実行例

```powershell
HlsHealthCheck.exe --cli --url=https://devstreaming-cdn.apple.com/videos/streaming/examples/bipbop_4x3/bipbop_4x3_variant.m3u8 --bytes=1048576 -n=3 --parts
```

標準出力には、1回の実行につき1行のJSONを出力します。

```json
{"url":"https://example.test/live/master.m3u8","status":200,"contentType":"application/vnd.apple.mpegurl","ttfb_ms":183,"throughput_mbps_median":12.7,"throughput_samples_mbps":[12.1,12.7,13.0],"range_bytes":1048576,"attempts":3,"stop":"OK（更新確認：SEG更新／Td=6s）","range":"OK（206応答）","cors":"OK（ACAO=*）","latency_sec":8.4,"ready":"OK（READY）"}
```

### 終了コード

| コード | 意味 |
| --- | --- |
| `0` | OK（READY） |
| `1` | WARN（CHECK） |
| `2` | NG（NOT READY） |
| `3` | 引数不備または実行エラー |

## しきい値設定

実行ファイルと同じフォルダーの `hls_diag_settings.json` で、TTFB、スループット、遅延の判定しきい値を上書きできます。ファイルがない場合は内蔵値を使用します。

```jsonc
{
  "TtfbWarnMs": 800,
  "TtfbNgMs": 1500,
  "ThruOkMbps": 8.0,
  "ThruWarnMbps": 3.0,
  "LatencyOkSec": 12.0,
  "LatencyWarnSec": 20.0
}
```

キー名の大文字小文字は区別せず、コメントと末尾カンマを許容します。

## 品質確認

外部テストフレームワークに依存しない回帰テストを `HlsHealthCheck.Tests` に収録しています。CLI引数、エラーJSON、バリアント選択、拡張子なしセグメント、LL-HLS PART、中央値計算、相対URL解決を検証します。

```powershell
dotnet run --project HlsHealthCheck.Tests/HlsHealthCheck.Tests.csproj --configuration Release
```

GitHub ActionsではWindows環境で.NET 8のReleaseビルドと回帰テストを実行します。

## ライセンス

HlsHealthCheckのオリジナルソースコードは[MIT License](LICENSE.md)です。

Copyright (c) 2025 Keisuke Katahira

自己完結型配布物に含まれる第三者コンポーネントについては、[NOTICE.md](NOTICE.md)を参照してください。
