using System.Diagnostics;

namespace MyApp.Killcmd
{
    public static class Killcmd
    {
        public static void KillBrowser(string browserName)
        {
            // 指定したブラウザのプロセスを取得し、すべて終了する
            Process[] processes = Process.GetProcessesByName(browserName);
            foreach (var process in processes)
            {
                process.Kill();
            }
        }
    }
}