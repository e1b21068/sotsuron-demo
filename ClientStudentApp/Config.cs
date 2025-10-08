
using static System.Net.WebRequestMethods;

namespace MyApp.Config
{
    public static class Config
    {
        public static string ipaddress()
        {
            return "https://(バックエンドAPI)/student";
        }
    }
}
     // https://(バックエンドAPI)/tt_system/