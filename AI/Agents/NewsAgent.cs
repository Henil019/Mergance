using Mergance.AI.Tools;
using Mergance.Models;

namespace Mergance.AI.Agents
{
    public class NewsAgent
    {
        private readonly NewsTool _newsTool;

        public NewsAgent(NewsTool newsTool)
        {
            _newsTool = newsTool;
        }

        public async Task<List<News>> AnalyzeNews(string ticker)
        {
            if (string.IsNullOrWhiteSpace(ticker))
                return new List<News>();

            ticker = ticker.Trim().ToUpper();

            var news = await _newsTool.GetNewsObjects(ticker);

            return news;
        }
    }
}
