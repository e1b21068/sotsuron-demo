using Serilog;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace MyApp.LogRunningProcesses
{
    public static class LogRunningProcesses
    {
        public static void LogProcesses()
        {
            // 現在実行中のプロセスを取得
            var processes = Process.GetProcesses();
            // プロセス名でグループ化
            var groupedProcesses = processes
                .GroupBy(p => p.ProcessName)
                .ToList();
            Log.Warning("起動中のプロセスを取得");
            // グループごとに表示
            foreach (var group in groupedProcesses)
            {
                try
                {
                    Log.Warning($"Process: {group.Key}, Count: {group.Count()}");
                    // プロセスのウィンドウタイトルを含めて、プロセス名をログに表示
                    Console.WriteLine($"Process: {group.Key} , Count:  {group.Count()}");
                }
                catch (Exception ex)
                {
                    Log.Warning($"Error retrieving process info: {ex.Message}");
                    // エラーが発生した場合は例外をログに出力
                    Console.WriteLine($"Error retrieving process info: {ex.Message}");
                }
            }
            Log.Warning("起動中のプロセスを取得しました");
        }
    }
}