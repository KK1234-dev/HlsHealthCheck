namespace HlsHealthCheck
{
    internal static class Program
    {
        //アプリケーションのエントリポイント
        [STAThread]
        static void Main(string[] args)
        {
            // CLI モード（--cli 指定時）
            if (args != null && args.Length > 0 && ArgsHas(args, "--cli"))
            {
                EnsureConsole();
                var opt = HlsHealthCheck.MainForm.CliOptions.FromArgs(args);
                try
                {
                    var exit = HlsHealthCheck.MainForm.RunCliAsync(opt, System.Threading.CancellationToken.None).GetAwaiter().GetResult();
                    Environment.Exit(exit);
                    return;
                }
                catch (Exception ex)
                {
                    // フォールバック：エラー内容を JSON で出力し、終了コード 3 で終了
                    try
                    {
                        Console.WriteLine("{\"error\":\"" + Escape(ex.Message) + "\",\"type\":\"" + ex.GetType().Name + "\"}");
                    }
                    catch { }
                    Environment.Exit(3);
                    return;
                }
            }
            // WinForms UI
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }

        private static bool ArgsHas(string[] args, string key)
        {
            foreach (var a in args)
            {
                if (string.Equals(a, key, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        // コンソール：親プロセスにアタッチ（失敗時は新規割り当てをする）
        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AttachConsole(int dwProcessId);
        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AllocConsole();
        private const int ATTACH_PARENT_PROCESS = -1;

        private static void EnsureConsole()
        {
            try
            {
                if (!AttachConsole(ATTACH_PARENT_PROCESS))
                {
                    AllocConsole();
                }
            }
            catch { }
        }

        private static string Escape(string s) => (s ?? string.Empty).Replace("\\", "\\\\").Replace("\"", "\\\"");
    }
}