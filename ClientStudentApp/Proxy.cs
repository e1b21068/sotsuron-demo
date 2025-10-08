using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Microsoft.Win32;
using System;
using System.IO;

namespace MyApp.Proxy
{
    public static class Proxy
    {
        public static void SaveProxy()
        {
            string executablePath = AppDomain.CurrentDomain.BaseDirectory;

            string ServerfilePath = Path.Combine(executablePath, "SaveProxyServer.txt");
            string proxyserverdata = CheckRegistryProxyServerSettings();
            // StreamWriter���g�p���ăt�@�C���Ƀf�[�^����������
            using (var writer = new StreamWriter(ServerfilePath, append: false))
            {
                writer.WriteLine(proxyserverdata);
            }

            string EnablefilePath = Path.Combine(executablePath, "SaveProxyEnable.txt");
            string proxyenabledata = CheckRegistryProxyEnableSettings();
            // StreamWriter���g�p���ăt�@�C���Ƀf�[�^����������
            using (var writer = new StreamWriter(EnablefilePath, append: false))
            {
                writer.WriteLine(proxyenabledata);
            }
        }

        public static string CheckRegistryProxyServerSettings()
        {
            string proxyServer = string.Empty;

            // ���W�X�g���̃L�[���J��
            using (RegistryKey registry = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Internet Settings"))
            {
                if (registry != null)
                {
                    // ProxyServer�l���擾
                    proxyServer = registry.GetValue("ProxyServer") as string;
                }
            }
            return proxyServer;

        }

        public static string CheckRegistryProxyEnableSettings()
        {
            string proxyEnable = string.Empty;

            // ���W�X�g���̃L�[���J��
            using (RegistryKey registry = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Internet Settings"))
            {
                if (registry != null)
                {
                    // ProxyEnable�l���擾
                    proxyEnable = registry.GetValue("ProxyEnable")?.ToString();
                }
            }
            return proxyEnable;

        }

        public static void SetProxy(string ports)
        {
            string IP = "http://(サーバIP):";
            string port = ports;

            string proxyServer = IP + port;

            // ���W�X�g���̃L�[���J��
            using (RegistryKey registry = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Internet Settings", true))
            {
                if (registry != null)
                {
                    // ProxyServer�l��ݒ�
                    registry.SetValue("ProxyServer", proxyServer, RegistryValueKind.String);
                    // ProxyEnable�l��ݒ�
                    registry.SetValue("ProxyEnable", 1, RegistryValueKind.DWord);   
                }
            }

        }

        public static string LoadLocalDataWithStreamReader(string filePath)
        {
            if (File.Exists(filePath))
            {
                using (var reader = new StreamReader(filePath))
                {
                    return reader.ReadToEnd(); // �t�@�C���S�̂�ǂݍ���
                }
            }
            else
            {
                return "0"; // �t�@�C�������݂��Ȃ��ꍇ��0�̕������Ԃ�
            }
        }

        public static void UnSetProxy()
        {
            // ���W�X�g���̃L�[���J��
            using (RegistryKey registry = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Internet Settings", true))
            {
                if (registry != null)
                {
                    // ProxyServer�l��ݒ�
                    registry.SetValue("ProxyServer", 0, RegistryValueKind.String);
                    // �v���L�V�𖳌��ɂ���
                    registry.SetValue("ProxyEnable", 0, RegistryValueKind.DWord);
                }
            }

        }
    }
}