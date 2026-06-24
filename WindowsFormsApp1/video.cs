using HtmlAgilityPack;
using System;
using System.Net;
using System.Text.RegularExpressions;

namespace WindowsFormsApp1
{
    internal class video
    {
        // private const string YOUTUBE_API_KEY = "YOUR_API_KEY_HERE"; // 여기에 발급받은 키 입력
        private const string YOUTUBE_API_KEY = "AIzaSyClb2X5zt3-9XY8ZHe1CY6xwx9cMi568k0"; // 테스트용

        public string takeVideoId(string title, string singer)
        {
            try
            {
                string query = Uri.EscapeDataString(title + " " + singer);
                string url = $"https://www.googleapis.com/youtube/v3/search?part=snippet&q={query}&type=video&maxResults=1&key={YOUTUBE_API_KEY}";

                using (var client = new WebClient())
                {
                    client.Encoding = System.Text.Encoding.UTF8;
                    string json = client.DownloadString(url);
                    var match = Regex.Match(json, "\"videoId\"\\s*:\\s*\"([^\"]+)\"");
                    if (match.Success)
                        return match.Groups[1].Value;
                }
            }
            catch { }

            return string.Empty;
        }

        public string takeSongId(string title, string singer)
        {
            try
            {
                string url = "https://www.melon.com/search/song/index.htm?q=" + Uri.EscapeDataString(title) + "&section=&searchGnbYn=Y&kkoSpl=N&kkoDpType=";
                HtmlWeb web = new HtmlWeb();
                web.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";
                HtmlAgilityPack.HtmlDocument doc = web.Load(url);

                HtmlNode idNode = doc.DocumentNode.SelectSingleNode("//*[@id='frm_defaultList']/div/table/tbody/tr[1]/td[3]/div/div/a[1]");
                if (idNode == null) return string.Empty;

                string href = idNode.GetAttributeValue("href", "");
                string temp = href.Substring(href.LastIndexOf("(") + 2);
                string[] parts = temp.Split('\'');
                return parts[0];
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
