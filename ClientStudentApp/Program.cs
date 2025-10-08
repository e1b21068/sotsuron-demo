using Avalonia;
using System;
using System.Management;
using System.Threading;

namespace ClientStudentApp
{
    internal class Program
    {

        // ミューテックスを定義
        static Mutex mutex = new Mutex(true, "{C1F76B5A-959A-475F-8242-292AB2E7177D}");
        // {C1F76B5A-959A-475F-8242-292AB2E7177D}

        // Initialization code. Don't use any Avalonia, third-party APIs or any
        // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
        // yet and stuff might break.
        [STAThread]
        public static void Main(string[] args)
        {
            
            Console.WriteLine("プログラムを続行します。");
            // ミューテックスをチェックして、すでにアプリが起動しているか確認
            if (mutex.WaitOne(TimeSpan.Zero, true))
            {
                try
                {
                    // Avaloniaアプリケーションの実行
                    BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
                }
                finally
                {
                    // ミューテックスを解放
                    mutex.ReleaseMutex();
                }
            }
            else
            {
                // すでに起動している場合の処理
                Console.WriteLine("このアプリケーションは既に実行されています。");
            }
        }

        // Avalonia configuration, don't remove; also used by visual designer.
        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .WithInterFont()
                .LogToTrace()
                .With(new SkiaOptions { MaxGpuResourceSizeBytes = 16 * 1024 * 1024 });
    }
}
