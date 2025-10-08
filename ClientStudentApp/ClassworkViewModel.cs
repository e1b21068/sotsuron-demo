using Newtonsoft.Json;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Reactive;
using System.Text;
using System.Threading.Tasks;
using MyApp.Config;

namespace YourNamespace
{
    public class ClassworkViewModel : ReactiveObject
    {
        private ObservableCollection<Dictionary<string, object>> _containerList;
        public ObservableCollection<Dictionary<string, object>> ContainerList
        {
            get => _containerList;
            set => this.RaiseAndSetIfChanged(ref _containerList, value);
        }

        private Dictionary<string, object> _selectedContainer;
        public Dictionary<string, object> SelectedContainer
        {
            get => _selectedContainer;
            set
            {
                this.RaiseAndSetIfChanged(ref _selectedContainer, value);
                this.RaisePropertyChanged(nameof(SelectedContainerName));
                this.RaisePropertyChanged(nameof(SelectedContainerJpName));
                this.RaisePropertyChanged(nameof(SelectedContainerPorts));

                // 選択が変更されたときにイベントを発生させる
                OnSelectedContainerChanged?.Invoke(this, EventArgs.Empty);

            }
        }

        // イベントハンドラのデリゲート
        public event EventHandler<EventArgs> OnSelectedContainerChanged;

        public string SelectedContainerName => SelectedContainer != null && SelectedContainer.ContainsKey("name")
            ? SelectedContainer["name"].ToString()
            : string.Empty;

        public string SelectedContainerJpName
        {
            get
            {
                if (SelectedContainer != null && SelectedContainer.ContainsKey("JpName"))
                {
                    return SelectedContainer["JpName"].ToString();
                }
                return string.Empty;
            }
        }

        public string SelectedContainerPorts
        {
            get
            {
                if (SelectedContainer != null && SelectedContainer.ContainsKey("ports"))
                {
                    var ports = SelectedContainer["ports"];
                    if (ports is IEnumerable<object> enumerablePorts)
                    {
                        return string.Join(", ", enumerablePorts.Select(p => p.ToString()));
                    }
                    return SelectedContainer["ports"].ToString();
                }
                return string.Empty;
            }
        }


        public ReactiveCommand<Unit, Unit> SubmitDataCommand { get; }

        public ClassworkViewModel()
        {
            ContainerList = new ObservableCollection<Dictionary<string, object>>();

            ContainerData();

            if (ContainerList == null) {
                // 初期データ
                ContainerList = new ObservableCollection<Dictionary<string, object>>
                {
                    new Dictionary<string, object> { {"id", 1}, {"type", "test"}, {"ports", 100}, {"name", "ソフトウェア工学演習" }, {"JpName", "ソフトウェア工学演習"} },
                    new Dictionary<string, object> { {"id", 2}, {"type", "test"}, {"ports", 200}, {"name", "デバッグ用初期値"}, {"JpName", "デバッグ用初期値" } }
                };
            }

        }

        private void PrintContainerList()
        {
            foreach (var container in ContainerList)
            {
                Console.WriteLine("----- New Entry -----");
                foreach (var kvp in container)
                {
                    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
                }
            }
        }

        public async Task ContainerData()
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    var ip = Config.ipaddress();
                    var url = ip + "/get_containers";

                    var data = new { label = "lecture" }; //授業用
                    string jsonContent = JsonConvert.SerializeObject(data);
                    StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(url, content);

                    if (response.IsSuccessStatusCode)
                    {
                        string responseData = await response.Content.ReadAsStringAsync();
                        Console.WriteLine("Response from server: " + responseData);
                        
                        var receivedData = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(responseData);

                        // ContainerList の更新または追加
                        foreach (var receivedItem in receivedData)
                        {
                            var matchingItem = ContainerList.FirstOrDefault(item => item["JpName"].ToString() == receivedItem["JpName"].ToString());

                            if (matchingItem != null)
                            {
                                // 既存項目の更新 (必要に応じて)
                                matchingItem["id"] = receivedItem["ID"];
                                matchingItem["type"] = receivedItem["Type"];
                                matchingItem["ports"] = receivedItem["Ports"];
                                matchingItem["name"] = receivedItem["Names"];
                            }
                            else
                            {
                                // 新しい項目を追加
                                ContainerList.Add(new Dictionary<string, object>
                                    {
                                        {"id", receivedItem["ID"]},
                                        {"type", receivedItem["Type"]},
                                        {"ports", receivedItem["Ports"]},
                                        {"name", receivedItem["Names"]},
                                        {"JpName", receivedItem["JpName"]}
                                    });
                            }

                            // コンソールログにリストデータを出力
                            PrintContainerList();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}