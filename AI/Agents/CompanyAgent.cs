using Mergance.Data;
using Mergance.Models;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json;

namespace Mergance.AI.Agents
{
    public class CompanyAgent
    {
        private readonly HttpClient _httpClient;
        private readonly ApplicationDbContext _context;
        private readonly FinancialAgent _financialAgent;
        private readonly NewsAgent _newsAgent;
        private readonly RiskAgent _riskAgent;
        private readonly DealAnalystAgent _dealAnalystAgent;

        public CompanyAgent(
            HttpClient httpClient,
            ApplicationDbContext context,
            FinancialAgent financialAgent,
            NewsAgent newsAgent,
            RiskAgent riskAgent,
            DealAnalystAgent dealAnalystAgent)
        {
            _httpClient = httpClient;
            _context = context;
            _financialAgent = financialAgent;
            _newsAgent = newsAgent;
            _riskAgent = riskAgent;
            _dealAnalystAgent = dealAnalystAgent;
        }

        public async Task<string> AnalyzeDeal(string ticker)
        {
            ticker = ticker.Trim().ToUpper();

            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.Ticker == ticker);

            if (company == null)
                throw new Exception("Company not found.");

            var financialData =
                await _financialAgent.AnalyzeFinancials(ticker);

            if (financialData == null)
                throw new Exception("Financial data not found.");

            var news = await _context.News
                .Where(n => n.CompanyId == company.Id)
                .ToListAsync();

            var risks = await AnalyzeRisks(ticker);

            var prompt = _dealAnalystAgent.BuildAnalysisPrompt(
                company,
                financialData,
                news,
                risks);

            return await AskLlama(prompt);
        }

        public async Task<string> AskLlama(string question)
        {
            var request = new
            {
                model = "llama3.1:8b",
                prompt = question,
                stream = false
            };

            var json = JsonSerializer.Serialize(request);

            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync(
                "http://localhost:11434/api/generate",
                content);

            response.EnsureSuccessStatusCode();

            var responseText =
                await response.Content.ReadAsStringAsync();

            var result =
                JsonSerializer.Deserialize<JsonElement>(responseText);

            return result.GetProperty("response").GetString();
        }

        public async Task SaveCompanyFinancialData(string ticker)
        {
            ticker = ticker.Trim().ToUpper();

            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.Ticker == ticker);

            if (company == null)
                throw new Exception(
                    "Company not found in database: " + ticker);

            var financialData =
                await _financialAgent.AnalyzeFinancials(ticker);

            if (financialData == null)
                throw new Exception(
                    "SEC financial data is null for: " + ticker);

            company.Revenue = financialData.Revenue;
            company.Profit = financialData.Profit;
            company.Debt = financialData.Debt;
            company.Cash = financialData.Cash;
            company.GrowthRate = financialData.GrowthRate;
            company.ProfitMargin = financialData.ProfitMargin;

            await _context.SaveChangesAsync();
        }

        public async Task SaveCompanyNews(string ticker)
        {
            ticker = ticker.Trim().ToUpper();

            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.Ticker == ticker);

            if (company == null)
                throw new Exception(
                    "Company not found in database: " + ticker);

            var newsList =
                await _newsAgent.AnalyzeNews(ticker);

            foreach (var newsItem in newsList)
            {
                bool alreadyExists =
                    await _context.News.AnyAsync(
                        n => n.CompanyId == company.Id &&
                             n.Link == newsItem.Link);

                if (alreadyExists)
                    continue;

                newsItem.CompanyId = company.Id;
                newsItem.Signal = GetNewsSignal(newsItem.Title);

                _context.News.Add(newsItem);
            }

            await _context.SaveChangesAsync();
        }

        private string GetNewsSignal(string title)
        {
            string text = title.ToLower();

            if (text.Contains("profit") ||
                text.Contains("growth") ||
                text.Contains("growing") ||
                text.Contains("revenue") ||
                text.Contains("record") ||
                text.Contains("partnership") ||
                text.Contains("deal") ||
                text.Contains("buy") ||
                text.Contains("upgrade") ||
                text.Contains("dividend") ||
                text.Contains("beat") ||
                text.Contains("surges") ||
                text.Contains("rally") ||
                text.Contains("gains"))
            {
                return "Positive";
            }

            if (text.Contains("loss") ||
                text.Contains("decline") ||
                text.Contains("layoff") ||
                text.Contains("lawsuit") ||
                text.Contains("warning") ||
                text.Contains("fall") ||
                text.Contains("downgrade") ||
                text.Contains("miss") ||
                text.Contains("plunge") ||
                text.Contains("drop") ||
                text.Contains("slump") ||
                text.Contains("sell"))
            {
                return "Negative";
            }

            return "Neutral";
        }

        public async Task<List<string>> AnalyzeRisks(string ticker)
        {
            ticker = ticker.Trim().ToUpper();

            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.Ticker == ticker);

            if (company == null)
                throw new Exception("Company not found.");

            var financialData = new FinancialData
            {
                Revenue = company.Revenue,
                Profit = company.Profit,
                Debt = company.Debt,
                Cash = company.Cash,
                GrowthRate = company.GrowthRate,
                ProfitMargin = company.ProfitMargin
            };

            var news = await _context.News
                .Where(n => n.CompanyId == company.Id)
                .ToListAsync();

            int positiveNews =
                news.Count(n => n.Signal == "Positive");

            int negativeNews =
                news.Count(n => n.Signal == "Negative");

            return _riskAgent.IdentifyRisks(
                financialData,
                positiveNews,
                negativeNews);
        }
    }
}
