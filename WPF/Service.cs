using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;

namespace WPF
{
    public class Service
    {
        public async Task<string> LoginAsync(string userName)
        {
            var macAddress = DeviceHelper.GetMacAddress();
            var url =
                    $"http://192.168.0.2:5000/api/User/login" +
                    $"?mac={Uri.EscapeDataString(macAddress)}" +
                    $"&userName={Uri.EscapeDataString(userName)}";
            using var client = new HttpClient();
            var res = await client.PostAsync(url, null);

            if (!res.IsSuccessStatusCode)
                throw new Exception(await res.Content.ReadAsStringAsync());

            var json = await res.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            Guid userId = root.GetProperty("userId").GetGuid();
            userName = root.GetProperty("userName").GetString();

            // (optional) lưu session
            Session.UserId = userId;
            Session.UserName = userName;

            return userName;
        }

        public static class Session
        {
            public static Guid UserId { get; set; }
            public static string UserName { get; set; }
        }
    }
}
