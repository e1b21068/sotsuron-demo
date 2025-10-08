using Avalonia.Controls;
using System.Management;
using System;

namespace YourNamespace
{
    public partial class HomeView : UserControl
    {

        public HomeView()
        {
            InitializeComponent();

            CheckAntivirusStatus();
        }

        private void OnNavigateToClassworkView(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var mainWindow = (Window)this.VisualRoot;
            mainWindow.Content = new ClassworkView();
        }
        private void OnNavigateToTestStartView(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var mainWindow = (Window)this.VisualRoot;
            mainWindow.Content = new LoginView();
        }

        private void CheckAntivirusStatus()
        {
            var scope = new ManagementScope(@"\\.\root\SecurityCenter2");
            var searcher = new ManagementObjectSearcher(scope, new ObjectQuery("SELECT * FROM AntiVirusProduct"));

            foreach (var antivirus in searcher.Get())
            {
                string antivirusName = antivirus["displayName"]?.ToString() ?? "Unknown";
                int productState = Convert.ToInt32(antivirus["productState"]);

                Console.WriteLine("Antivirus Name: " + antivirusName);
                Console.WriteLine("Status: " + productState);

                switch (antivirusName)
                {
                    case "Windows Defender":
                        Console.WriteLine("Windows Defender AntiVirus detected. Processing WindowsDefender-specific tasks...");
                        break;

                    case "Norton":
                        Console.WriteLine("Norton AntiVirus detected. Processing Norton-specific tasks...");
                        // Norton用の処理
                        Norton.Text = $"{antivirusName}が起動している場合、停止してください.";
                        break;

                    case "McAfee":
                        Console.WriteLine("McAfee AntiVirus detected. Processing McAfee-specific tasks...");
                        // McAfee用の処理
                        McAfee.Text = $"{antivirusName}が起動している場合、停止してください.";
                        break;

                    case "Avast":
                        Console.WriteLine("Avast AntiVirus detected. Processing Avast-specific tasks...");
                        // Avast用の処理
                        Avast.Text = $"{antivirusName}が起動している場合、停止してください.";
                        break;

                    case "Kaspersky":
                        Console.WriteLine("Kaspersky AntiVirus detected. Processing Kaspersky-specific tasks...");
                        // Kaspersky用の処理
                        Kaspersky.Text = $"{antivirusName}が起動している場合、停止してください.";
                        break;

                    case "Bitdefender":
                        Console.WriteLine("Bitdefender AntiVirus detected. Processing Bitdefender-specific tasks...");
                        // Bitdefender用の処理
                        Bitdefender.Text = $"{antivirusName}が起動している場合、停止してください.";
                        break;
    
                    case "ESET NOD32":
                        Console.WriteLine("ESET NOD32 AntiVirus detected. Processing ESET NOD32-specific tasks...");
                        // ESET NOD32用の処理
                        ESETNOD32.Text = $"{antivirusName}が起動している場合、停止してください.";
                        break;
    
                    case "Trend Micro":
                        Console.WriteLine("Trend Micro AntiVirus detected. Processing Trend Micro-specific tasks...");
                        // Trend Micro用の処理
                        TrendMicro.Text = $"{antivirusName}が起動している場合、停止してください.";
                        break;
    
                    default:
                        Console.WriteLine("Unknown or unsupported AntiVirus detected: " + antivirusName);
                        // その他のアンチウイルス用の処理
                        Unknown.Text = "Unknown or unsupported AntiVirus detected: " + antivirusName;
                        break;
                }
            }
        }
    }
}