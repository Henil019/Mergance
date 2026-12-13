
using Mergance.AI.Agents;
using Mergance.Data;
using Mergance.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using Mergance.Filters;

namespace Mergance.Controllers
{
    [SessionAuth]
    public class DealController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly DealAnalystAgent _dealAnalystAgent;

        public DealController(
            ApplicationDbContext context,
            DealAnalystAgent dealAnalystAgent)
        {
            _context = context;
            _dealAnalystAgent = dealAnalystAgent;
        }

        // Show all deals
        public async Task<IActionResult> Index()
        {
            var deals = await _context.Deals
                .ToListAsync();

            return View(deals);
        }

        // Show Create page
        public IActionResult Create()
        {
            return View();
        }

        // Save Deal
        [HttpPost]
        public async Task<IActionResult> Create(Deal deal)
        {
            if (ModelState.IsValid)
            {
                deal.CreatedDate = DateTime.Now;

                _context.Deals.Add(deal);

                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            return View(deal);
        }

        // Show Deal Details
        public async Task<IActionResult> Details(int id)
        {
            var deal = await _context.Deals
                .FirstOrDefaultAsync(d => d.Id == id);

            if (deal == null)
            {
                return NotFound();
            }

            var dealCompanies = await _context.DealCompanies
                .Where(dc => dc.DealId == id)
                .ToListAsync();

            var companyIds = dealCompanies
                .Select(dc => dc.CompanyId)
                .ToList();

            var companies = await _context.Companies
                .Where(c => companyIds.Contains(c.Id))
                .ToListAsync();

            ViewBag.Companies = companies;

            ViewBag.Signals = new Dictionary<int, string>();
            ViewBag.Scores = new Dictionary<int, int>();
            ViewBag.Categories = new Dictionary<int, string>();
            ViewBag.PositiveNews = new Dictionary<int, int>();
            ViewBag.NegativeNews = new Dictionary<int, int>();

            foreach (var company in companies)
            {
                var news = await _context.News
                    .Where(n => n.CompanyId == company.Id)
                    .ToListAsync();

                var result = AnalyzeCompany(company, news);

                ViewBag.Signals[company.Id] = result.Signal;
                ViewBag.Scores[company.Id] = result.Score;
                ViewBag.Categories[company.Id] = result.Category;
                ViewBag.PositiveNews[company.Id] = result.PositiveNews;
                ViewBag.NegativeNews[company.Id] = result.NegativeNews;
            }

            return View(deal);
        }

        // Show Deal Summary
        public async Task<IActionResult> Summary(int id)
        {
            var deal = await _context.Deals
                .FirstOrDefaultAsync(d => d.Id == id);

            if (deal == null)
            {
                return NotFound();
            }

            var dealCompanies = await _context.DealCompanies
                .Where(dc => dc.DealId == id)
                .ToListAsync();

            var companyIds = dealCompanies
                .Select(dc => dc.CompanyId)
                .ToList();

            var companies = await _context.Companies
                .Where(c => companyIds.Contains(c.Id))
                .ToListAsync();

            ViewBag.Deal = deal;
            ViewBag.Companies = companies;

            ViewBag.Signals = new Dictionary<int, string>();
            ViewBag.Scores = new Dictionary<int, int>();
            ViewBag.Categories = new Dictionary<int, string>();
            ViewBag.PositiveNews = new Dictionary<int, int>();
            ViewBag.NegativeNews = new Dictionary<int, int>();

            foreach (var company in companies)
            {
                var news = await _context.News
                    .Where(n => n.CompanyId == company.Id)
                    .ToListAsync();

                var result = AnalyzeCompany(company, news);

                ViewBag.Signals[company.Id] = result.Signal;
                ViewBag.Scores[company.Id] = result.Score;
                ViewBag.Categories[company.Id] = result.Category;
                ViewBag.PositiveNews[company.Id] = result.PositiveNews;
                ViewBag.NegativeNews[company.Id] = result.NegativeNews;
            }

            return View();
        }

        // AI analysis of the whole deal
        public async Task<IActionResult> AIAnalysis(int id)
        {
            var deal = await _context.Deals
                .FirstOrDefaultAsync(d => d.Id == id);

            if (deal == null)
            {
                return NotFound();
            }

            var dealCompanies = await _context.DealCompanies
                .Where(dc => dc.DealId == id)
                .ToListAsync();

            var companyIds = dealCompanies
                .Select(dc => dc.CompanyId)
                .ToList();

            var companies = await _context.Companies
                .Where(c => companyIds.Contains(c.Id))
                .ToListAsync();

            if (companies.Count == 0)
            {
                ViewBag.Error =
                    "No target companies have been added to this deal.";

                ViewBag.Deal = deal;

                return View();
            }

            var scores = new Dictionary<int, int>();
            var signals = new Dictionary<int, string>();
            var categories = new Dictionary<int, string>();
            var positiveNews = new Dictionary<int, int>();
            var negativeNews = new Dictionary<int, int>();

            foreach (var company in companies)
            {
                var news = await _context.News
                    .Where(n => n.CompanyId == company.Id)
                    .ToListAsync();

                var result = AnalyzeCompany(company, news);

                scores[company.Id] = result.Score;
                signals[company.Id] = result.Signal;
                categories[company.Id] = result.Category;
                positiveNews[company.Id] = result.PositiveNews;
                negativeNews[company.Id] = result.NegativeNews;
            }

            var prompt =
                _dealAnalystAgent.BuildDealAnalysisPrompt(
                    deal,
                    companies,
                    scores,
                    signals,
                    categories,
                    positiveNews,
                    negativeNews);

            ViewBag.Deal = deal;
            ViewBag.Analysis = await AskLlama(prompt);

            return View();
        }

        // Send prompt to Llama
        private async Task<string> AskLlama(string prompt)
        {
            using var client = new HttpClient();

            var request = new
            {
                model = "llama3.1:8b",
                prompt = prompt,
                stream = false
            };

            var json =
                System.Text.Json.JsonSerializer.Serialize(request);

            var content = new StringContent(
                json,
                System.Text.Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync(
                "http://localhost:11434/api/generate",
                content);

            response.EnsureSuccessStatusCode();

            var responseText =
                await response.Content.ReadAsStringAsync();

            var result =
                System.Text.Json.JsonSerializer
                    .Deserialize<System.Text.Json.JsonElement>(
                        responseText);

            return result
                .GetProperty("response")
                .GetString() ?? "";
        }

        // Show companies that can be added to a deal
        public async Task<IActionResult> AddCompany(int dealId)
        {
            var deal = await _context.Deals
                .FirstOrDefaultAsync(d => d.Id == dealId);

            if (deal == null)
            {
                return NotFound();
            }

            var companies = await _context.Companies
                .ToListAsync();

            ViewBag.Deal = deal;

            return View(companies);
        }

        // Add company to deal
        [HttpPost]
        public async Task<IActionResult> AddCompany(
            int dealId,
            int companyId)
        {
            bool alreadyAdded = await _context.DealCompanies
                .AnyAsync(dc =>
                    dc.DealId == dealId &&
                    dc.CompanyId == companyId);

            if (!alreadyAdded)
            {
                var dealCompany = new DealCompany
                {
                    DealId = dealId,
                    CompanyId = companyId
                };

                _context.DealCompanies.Add(dealCompany);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(
                "Details",
                new { id = dealId });
        }

        // Analyze one company for the deal
        private (
            int Score,
            string Signal,
            string Category,
            int PositiveNews,
            int NegativeNews
        ) AnalyzeCompany(
            Company company,
            List<News> news)
        {
            int positiveNews =
                news.Count(n => n.Signal == "Positive");

            int negativeNews =
                news.Count(n => n.Signal == "Negative");

            // Opportunity Score
            int score = 0;

            if (company.GrowthRate >= 20)
            {
                score += 40;
            }
            else if (company.GrowthRate >= 10)
            {
                score += 30;
            }
            else if (company.GrowthRate > 0)
            {
                score += 15;
            }

            if (company.ProfitMargin >= 25)
            {
                score += 30;
            }
            else if (company.ProfitMargin >= 15)
            {
                score += 20;
            }
            else if (company.ProfitMargin > 0)
            {
                score += 10;
            }

            if (positiveNews > negativeNews)
            {
                score += 30;
            }
            else if (positiveNews == negativeNews)
            {
                score += 15;
            }

            // Overall Signal
            string signal = "Neutral";

            int signalScore = 0;

            if (company.GrowthRate > 10)
            {
                signalScore++;
            }

            if (company.ProfitMargin > 15)
            {
                signalScore++;
            }

            if (positiveNews > negativeNews)
            {
                signalScore++;
            }

            if (negativeNews > positiveNews)
            {
                signalScore--;
            }

            if (signalScore >= 2)
            {
                signal = "Positive";
            }
            else if (signalScore <= -1)
            {
                signal = "Negative";
            }

            // Score Category
            string category = "Weak Signal";

            if (score >= 80)
            {
                category = "Strong Signal";
            }
            else if (score >= 60)
            {
                category = "Moderate Signal";
            }
            else if (score >= 40)
            {
                category = "Neutral Signal";
            }

            return (
                score,
                signal,
                category,
                positiveNews,
                negativeNews
            );
        }
    }
}

