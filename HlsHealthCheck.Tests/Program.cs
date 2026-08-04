using System.Text.Json;

namespace HlsHealthCheck.Tests;

internal static class Program
{
    private static int Main()
    {
        var tests = new (string Name, Action Run)[]
        {
            ("CLI options", TestCliOptions),
            ("CLI error JSON", TestCliErrorJson),
            ("Master playlist variant selection", TestVariantSelection),
            ("Extensionless media segment", TestExtensionlessSegment),
            ("LL-HLS part marker", TestPartMarker),
            ("Median calculation", TestMedian),
            ("Relative URL resolution", TestUrlResolution)
        };

        var failures = 0;
        foreach (var test in tests)
        {
            try
            {
                test.Run();
                Console.WriteLine($"PASS {test.Name}");
            }
            catch (Exception ex)
            {
                failures++;
                Console.Error.WriteLine($"FAIL {test.Name}: {ex.Message}");
            }
        }

        Console.WriteLine($"{tests.Length - failures}/{tests.Length} tests passed");
        return failures == 0 ? 0 : 1;
    }

    private static void TestCliOptions()
    {
        var options = MainForm.CliOptions.FromArgs(
        [
            "--url=https://example.test/live.m3u8",
            "--bytes=1024",
            "--attempts=99",
            "--parts",
            "--auth=Bearer test"
        ]);

        Equal("https://example.test/live.m3u8", options.Url);
        Equal(64 * 1024, options.RangeBytes);
        Equal(10, options.Attempts);
        Equal(true, options.IncludeParts);
        Equal("Bearer test", options.Auth);
    }

    private static void TestCliErrorJson()
    {
        var output = MainForm.SerializeCliError("URL contains \"invalid\" text", "ArgumentException");
        using var document = JsonDocument.Parse(output);
        Equal("URL contains \"invalid\" text", document.RootElement.GetProperty("error").GetString());
        Equal("ArgumentException", document.RootElement.GetProperty("type").GetString());
    }

    private static void TestVariantSelection()
    {
        const string master = """
            #EXTM3U
            #EXT-X-STREAM-INF:BANDWIDTH=64000
            audio/live
            #EXT-X-STREAM-INF:BANDWIDTH=2500000,RESOLUTION=1280x720
            video/index.m3u8?token=abc
            """;

        Equal("video/index.m3u8?token=abc", MainForm.FindHighestBandwidthVariantUri(master));
    }

    private static void TestExtensionlessSegment()
    {
        const string media = """
            #EXTM3U
            #EXT-X-TARGETDURATION:6
            #EXTINF:6.0,
            segments/100?token=abc
            #EXTINF:6.0,
            #EXT-X-BYTERANGE:1200@0
            segments/101?token=abc
            """;

        Equal("segments/101?token=abc", MainForm.GetLastSegment(media));
        Equal("SEG:segments/101?token=abc", MainForm.GetLastMarker(media, includeParts: false));
    }

    private static void TestPartMarker()
    {
        const string media = """
            #EXTM3U
            #EXTINF:6.0,
            segment-100
            #EXT-X-PART:DURATION=0.5,URI="part-101.1"
            #EXT-X-PART:DURATION=0.5,URI="part-101.2"
            """;

        Equal("PART:part-101.2", MainForm.GetLastMarker(media, includeParts: true));
    }

    private static void TestMedian()
    {
        Equal(3.0, MainForm.ComputeMedian([1.0, 3.0, 20.0]));
        Equal(6.0, MainForm.ComputeMedian([1.0, 2.0, 10.0, 20.0]));
        Equal(0.0, MainForm.ComputeMedian([]));
    }

    private static void TestUrlResolution()
    {
        Equal(
            "https://example.test/live/segments/100?token=abc",
            MainForm.CombineUrl("https://example.test/live/index.m3u8", "segments/100?token=abc"));
    }

    private static void Equal<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new InvalidOperationException($"expected <{expected}>, actual <{actual}>");
        }
    }
}
