using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.SetCurl
{
    public class StatusNotifier
    {
        public async Task NotifyStatusAsync(string user, string port)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {

                    var url = "https://(バックエンドAPI)/student/access_student";

                    var data = new { user = user, port = port };
                    string jsonContent = JsonConvert.SerializeObject(data);

                    client.DefaultRequestHeaders.Add("PortNumber", port);

                    StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(url, content);

                    string responseData = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("App user and port: " + responseData);

                }
            }catch (Exception ex)
            {
                Console.WriteLine($"SetCurlError: {ex.Message}");
            }
        }
    }
}