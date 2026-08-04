namespace HlsHealthCheck
{
    internal static class Program
    {
        // アプリケーションのエントリポイント
        [STAThread]
        private static void Main(string[] args)
        {
            // CLI モード（--cli 指定時）
            if (args.Length > 0 && ArgsHas(args, "--cli"))
            {
                EnsureConsole();
                var options = MainForm.CliOptions.FromArgs(args);
                try
                {
                    var exitCode = MainForm.RunCliAsync(options, CancellationToken.None)
                        .GetAwaiter()
                        .GetResult();
                    Environment.Exit(exitCode);
                    return;
                }
                catch (Exception ex)
                {
                    // フォールバック：エラー内容を JSON で出力し、終了コード 3 で終了
                    try
                    {
                        Console.WriteLine(MainForm.SerializeCliError(ex.Message, ex.GetType().Name));
                    }
                    catch
                    {
                    }

                    Environment.Exit(3);
                    return;
                }
            }

            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }

        private static bool ArgsHas(IEnumerable<string> args, string key)
        {
            return args.Any(arg => string.Equals(arg, key, StringComparison.OrdinalIgnoreCase));
        }

        // コンソール：親プロセスにアタッチ（失敗時は新規割り当てをする）
        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AttachConsole(int dwProcessId);

        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AllocConsole();

        private const int AttachParentProcess = -1;

        private static void EnsureConsole()
        {
            try
            {
                if (!AttachConsole(AttachParentProcess))
                {
                    AllocConsole();
                }
            }
            catch
            {
            }
        }
    }
}
