
using Microsoft.Win32;
using System;
using System.Diagnostics;

namespace MyApp.SetRegistry
{
    public static class SetRegistry
    {
        public static void CopilotSet()
        {
            string registryPath = @"Software\Policies\Microsoft\Windows";
            string keyName = "WindowsCopilot";
            string valueName = "TurnOffWindowsCopilot";

            try
            {
                // HKEY_CURRENT_USER\Software\Policies\Microsoft\Windows にアクセス
                using (RegistryKey registry = Registry.CurrentUser.OpenSubKey(registryPath, true))
                {
                    if (registry != null)
                    {
                        // WindowsCopilot キーを作成
                        using (RegistryKey copilotKey = registry.CreateSubKey(keyName))
                        {
                            if (copilotKey != null)
                            {
                                // TurnOffWindowsCopilot DWORD値を作成
                                copilotKey.SetValue(valueName, 1, RegistryValueKind.DWord);
                                Console.WriteLine($"Registry key {keyName} and DWORD {valueName} have been successfully created and set to 1.");
                            }
                        }
                        restart();
                    }
                    else
                    {
                        Console.WriteLine($"Failed to access registry path: {registryPath}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }

        public static void CopilotUnSet()
        {
            // レジストリのパスを指定
            string registryPath = @"Software\Policies\Microsoft\Windows";
            string keyName = "WindowsCopilot";
            string valueName = "TurnOffWindowsCopilot";

            try
            {
                // HKEY_CURRENT_USER\Software\Policies\Microsoft\Windows にアクセス
                using (RegistryKey registry = Registry.CurrentUser.OpenSubKey(registryPath, true))
                {
                    if (registry != null)
                    {
                        // WindowsCopilot キーにアクセス
                        using (RegistryKey copilotKey = registry.OpenSubKey(keyName, true))
                        {
                            if (copilotKey != null)
                            {
                                // TurnOffWindowsCopilot DWORD値を削除
                                copilotKey.DeleteValue(valueName, false);
                                Console.WriteLine($"Registry value {valueName} has been successfully deleted.");

                                // WindowsCopilot キーを削除
                                registry.DeleteSubKey(keyName);
                                Console.WriteLine($"Registry key {keyName} has been successfully deleted.");
                            }
                            else
                            {
                                Console.WriteLine($"Registry key {keyName} does not exist.");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Failed to access registry path: {registryPath}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
            finally
            {
                restart();
            }
        }

        public static void restart()
        {
            // グループポリシーの設定を更新
            Process.Start(new ProcessStartInfo
            {
                FileName = "gpupdate",
                Arguments = "/force",
                UseShellExecute = false,
                CreateNoWindow = true
            }).WaitForExit();
        }
    }
}