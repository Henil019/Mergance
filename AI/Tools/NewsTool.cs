using System.Xml.Linq;
using Mergance.Models;

namespace Mergance.AI.Tools
{
    public class NewsTool
    {
        public async Task<string> GetNews(string ticker)
        {
            if (string.IsNullOrWhiteSpace(ticker))
            {
                return "Please enter a ticker.";
            }

            ticker = ticker.Trim().ToUpper();

            string url =
                "https://feeds.finance.yahoo.com/rss/2.0/headline?s=" +
                ticker +
                "&region=US&lang=en-US";

            HttpClient client = new HttpClient();

            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "Mergance/1.0 (henilpatel0401@gmail.com)"
            );

            HttpResponseMessage response =
                await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                return "Unable to get news.";
            }

            string xml =
                await response.Content.ReadAsStringAsync();

            XDocument document =
                XDocument.Parse(xml);

            var articles = document
                .Descendants("item")
                .Take(5)
                .ToList();

            if (articles.Count == 0)
            {
                return "No news articles found.";
            }

            string result = "";

            foreach (var article in articles)
            {
                string title =
                    article.Element("title")?.Value ?? "";

                string link =
                    article.Element("link")?.Value ?? "";

                result +=
                    $"Title: {title}\n" +
                    $"Link: {link}\n\n";
            }

            return result;
        }
        
        public async Task<List<News>> GetNewsObjects(string ticker)
        {
            var newsList = new List<News>();

            if (string.IsNullOrWhiteSpace(ticker))
                return newsList;

            ticker = ticker.Trim().ToUpper();

            string url =
                "https://feeds.finance.yahoo.com/rss/2.0/headline?s=" +
                ticker +
                "&region=US&lang=en-US";

            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "Mergance/1.0 (henilpatel0401@gmail.com)"
            );

            HttpResponseMessage response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return newsList;

            string xml = await response.Content.ReadAsStringAsync();
            XDocument document = XDocument.Parse(xml);

            var articles = document.Descendants("item").Take(5).ToList();

            foreach (var article in articles)
            {
                string title = article.Element("title")?.Value ?? "";
                string link = article.Element("link")?.Value ?? "";
                string pubDateStr = article.Element("pubDate")?.Value ?? "";

                DateTime pubDate = DateTime.TryParse(pubDateStr, out DateTime parsedDate) 
                    ? parsedDate 
                    : DateTime.Now;

                newsList.Add(new News
                {
                    Title = title,
                    Link = link,
                    PublishedDate = pubDate
                });
            }

            return newsList;
        }
    }
}
