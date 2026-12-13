
using Mergance.AI.Agents;
using Mergance.Data;
using Mergance.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Mergance.Filters;

[SessionAuth]
public class CompanyController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly CompanyAgent _companyAgent;

    public CompanyController(
        ApplicationDbContext context,
        CompanyAgent companyAgent)
    {
        _context = context;
        _companyAgent = companyAgent;
    }

    public async Task<IActionResult> News(string ticker)
    {
        await _companyAgent.SaveCompanyNews(ticker);

        var company = await _context.Companies
            .FirstOrDefaultAsync(c => c.Ticker == ticker);

        if (company == null)
        {
            return NotFound();
        }

        return RedirectToAction("Details", new { id = company.Id });
    }

    public async Task<IActionResult> Index()    
    {
        return View(await _context.Companies.ToListAsync());
    }

    // GET: COMPANYS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var company = await _context.Companies
            .FirstOrDefaultAsync(m => m.Id == id);
        if (company == null)
        {
            return NotFound();
        }
        var news = await _context.News
        .Where(n => n.CompanyId == company.Id)
        .OrderByDescending(n => n.PublishedDate)
        .Take(5)
        .ToListAsync();

        ViewBag.News = news;

        return View(company);
    }

    // GET: COMPANYS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: COMPANYS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Ticker,Industry,Country,Description,Website,Revenue,Profit,Debt,Cash,GrowthRate,ProfitMargin")] Company company)
    {
        if (ModelState.IsValid)
        {
            _context.Add(company);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(company);
    }

    // GET: COMPANYS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var company = await _context.Companies.FindAsync(id);
        if (company == null)
        {
            return NotFound();
        }
        return View(company);
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Name,Ticker,Industry,Country,Description,Website,Revenue,Profit,Debt,Cash,GrowthRate,ProfitMargin")] Company company)
    {
        if (id != company.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(company);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CompanyExists(company.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(company);
    }

    // GET: COMPANYS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var company = await _context.Companies
            .FirstOrDefaultAsync(m => m.Id == id);
        if (company == null)
        {
            return NotFound();
        }

        return View(company);
    }

    // POST: COMPANYS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var company = await _context.Companies.FindAsync(id);
        if (company != null)
        {
            _context.Companies.Remove(company);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }


   
    
    private string GetOverallSignal(
    decimal growthRate,
    decimal profitMargin,
    int positiveNews,
    int negativeNews)
    {
        int score = 0;

        if (growthRate > 10)
            score++;

        if (profitMargin > 15)
            score++;

        if (positiveNews > negativeNews)
            score++;

        if (negativeNews > positiveNews)
            score--;

        if (score >= 2)
            return "Positive";

        if (score <= -1)
            return "Negative";

        return "Neutral";
    }
    private int GetOpportunityScore(
    decimal growthRate,
    decimal profitMargin,
    int positiveNews,
    int negativeNews)
    {
        int score = 0;

        // Revenue growth - maximum 40 points
        if (growthRate >= 20)
            score += 40;
        else if (growthRate >= 10)
            score += 30;
        else if (growthRate > 0)
            score += 15;

        // Profit margin - maximum 30 points
        if (profitMargin >= 25)
            score += 30;
        else if (profitMargin >= 15)
            score += 20;
        else if (profitMargin > 0)
            score += 10;

        // News - maximum 30 points
        if (positiveNews > negativeNews)
            score += 30;
        else if (positiveNews == negativeNews)
            score += 15;

        return score;
    }

    
    private List<string> GetScoreBreakdown(
    decimal growthRate,
    decimal profitMargin,
    int positiveNews,
    int negativeNews)
    {
        List<string> breakdown = new List<string>();

        // Revenue Growth
        if (growthRate >= 20)
            breakdown.Add("Revenue Growth: 40/40");
        else if (growthRate >= 10)
            breakdown.Add("Revenue Growth: 30/40");
        else if (growthRate > 0)
            breakdown.Add("Revenue Growth: 15/40");
        else
            breakdown.Add("Revenue Growth: 0/40");

        // Profit Margin
        if (profitMargin >= 25)
            breakdown.Add("Profit Margin: 30/30");
        else if (profitMargin >= 15)
            breakdown.Add("Profit Margin: 20/30");
        else if (profitMargin > 0)
            breakdown.Add("Profit Margin: 10/30");
        else
            breakdown.Add("Profit Margin: 0/30");

        // News
        if (positiveNews > negativeNews)
            breakdown.Add("News Signals: 30/30");
        else if (positiveNews == negativeNews)
            breakdown.Add("News Signals: 15/30");
        else
            breakdown.Add("News Signals: 0/30");

        return breakdown;
    }
   
    private bool CompanyExists(int? id)
    {
        return _context.Companies.Any(e => e.Id == id);
    }
    public async Task<IActionResult> Analysis(string ticker)
    {
        if (string.IsNullOrWhiteSpace(ticker))
        {
            return Content("Please enter a ticker.");
        }

        ticker = ticker.Trim().ToUpper();

        // Find company
        var company = await _context.Companies
            .FirstOrDefaultAsync(c => c.Ticker == ticker);

        if (company == null)
        {
            return Content("Company not found.");
        }

        // =========================================================
        // 1. Fetch and SAVE latest financial data + news
        // =========================================================

        string aiAnalysis =
            await _companyAgent.AnalyzeDeal(ticker);


        // =========================================================
        // 2. Reload company from database
        // =========================================================

        company = await _context.Companies
            .FirstOrDefaultAsync(c => c.Ticker == ticker);

        if (company == null)
        {
            return Content("Company not found after analysis.");
        }


        // =========================================================
        // 3. Get latest saved news
        // =========================================================

        var news = await _context.News
            .Where(n => n.CompanyId == company.Id)
            .ToListAsync();


        // =========================================================
        // 4. Count news signals
        // =========================================================

        int positiveNews =
            news.Count(n => n.Signal == "Positive");

        int negativeNews =
            news.Count(n => n.Signal == "Negative");


        // =========================================================
        // 5. Calculate overall signal
        // =========================================================

        string overallSignal =
            GetOverallSignal(
                company.GrowthRate,
                company.ProfitMargin,
                positiveNews,
                negativeNews
            );


        // =========================================================
        // 6. Get opportunity reasons
        // =========================================================

        var reasons =
            GetOpportunityReasons(
                company.GrowthRate,
                company.ProfitMargin,
                positiveNews,
                negativeNews
            );


        // =========================================================
        // 7. Get score breakdown
        // =========================================================

        var scoreBreakdown =
            GetScoreBreakdown(
                company.GrowthRate,
                company.ProfitMargin,
                positiveNews,
                negativeNews
            );
        var risks = await _companyAgent.AnalyzeRisks(ticker);

        ViewBag.Risks = risks;

        // =========================================================
        // 8. Send data to View
        // =========================================================

        ViewBag.ScoreBreakdown =
            scoreBreakdown;

        ViewBag.Reasons =
            reasons;

        ViewBag.PositiveNews =
            positiveNews;

        ViewBag.NegativeNews =
            negativeNews;

        ViewBag.TotalNews =
            news.Count;

        ViewBag.OverallSignal =
            overallSignal;

        ViewBag.AIAnalysis =
            aiAnalysis;


        // =========================================================
        // 9. Return UPDATED company
        // =========================================================

        return View(company);
    }
    private string GetScoreCategory(int score)
    {
        if (score >= 80)
            return "Strong Signal";

        if (score >= 60)
            return "Moderate Signal";

        if (score >= 40)
            return "Neutral Signal";

        return "Weak Signal";
    }
    private List<string> GetOpportunityReasons(
    decimal growthRate,
    decimal profitMargin,
    int positiveNews,
    int negativeNews)
    {
        List<string> reasons = new List<string>();

        if (growthRate > 10)
        {
            reasons.Add(
                "Revenue is growing strongly at " +
                growthRate + "%."
            );
        }

        if (profitMargin > 15)
        {
            reasons.Add(
                "Company has a healthy profit margin of " +
                profitMargin + "%."
            );
        }

        if (positiveNews > negativeNews)
        {
            reasons.Add(
                "Recent news contains more positive than negative signals."
            );
        }

        if (negativeNews > positiveNews)
        {
            reasons.Add(
                "Recent news contains more negative than positive signals."
            );
        }

        return reasons;
    }
    public async Task<IActionResult> Dashboard()
    {
        var companies = await _context.Companies.ToListAsync();

        ViewBag.Signals = new Dictionary<int, string>();
        ViewBag.PositiveNews = new Dictionary<int, int>();
        ViewBag.NegativeNews = new Dictionary<int, int>();
        ViewBag.Scores = new Dictionary<int, int>();
        ViewBag.ScoreCategories = new Dictionary<int, string>();

        foreach (var company in companies)
        {
            var news = await _context.News
                .Where(n => n.CompanyId == company.Id)
                .ToListAsync();

            int positiveNews = news.Count(n => n.Signal == "Positive");
            int negativeNews = news.Count(n => n.Signal == "Negative");

            string signal = GetOverallSignal(
                company.GrowthRate,
                company.ProfitMargin,
                positiveNews,
                negativeNews
            );

            int score = GetOpportunityScore(
                company.GrowthRate,
                company.ProfitMargin,
                positiveNews,
                negativeNews
            );
            string category = GetScoreCategory(score);

            ViewBag.Signals[company.Id] = signal;
            ViewBag.PositiveNews[company.Id] = positiveNews;
            ViewBag.NegativeNews[company.Id] = negativeNews;
            ViewBag.Scores[company.Id] = score;
            ViewBag.ScoreCategories[company.Id] = category;
        }

        return View(companies);
    }
    public async Task<IActionResult> Compare(string ticker1, string ticker2)
    {
        if (string.IsNullOrWhiteSpace(ticker1) ||
            string.IsNullOrWhiteSpace(ticker2))
        {
            return Content("Please enter two company tickers.");
        }

        ticker1 = ticker1.Trim().ToUpper();
        ticker2 = ticker2.Trim().ToUpper();

        var company1 = await _context.Companies
            .FirstOrDefaultAsync(c => c.Ticker == ticker1);

        var company2 = await _context.Companies
            .FirstOrDefaultAsync(c => c.Ticker == ticker2);

        if (company1 == null || company2 == null)
        {
            return Content("One or both companies not found.");
        }

        // Get news
        var news1 = await _context.News
            .Where(n => n.CompanyId == company1.Id)
            .ToListAsync();

        var news2 = await _context.News
            .Where(n => n.CompanyId == company2.Id)
            .ToListAsync();

        // Count news signals
        int positiveNews1 = news1.Count(n => n.Signal == "Positive");
        int negativeNews1 = news1.Count(n => n.Signal == "Negative");

        int positiveNews2 = news2.Count(n => n.Signal == "Positive");
        int negativeNews2 = news2.Count(n => n.Signal == "Negative");

        // Overall Signal
        string signal1 = GetOverallSignal(
            company1.GrowthRate,
            company1.ProfitMargin,
            positiveNews1,
            negativeNews1
        );

        string signal2 = GetOverallSignal(
            company2.GrowthRate,
            company2.ProfitMargin,
            positiveNews2,
            negativeNews2
        );

        // Opportunity Score
        int score1 = GetOpportunityScore(
            company1.GrowthRate,
            company1.ProfitMargin,
            positiveNews1,
            negativeNews1
        );

        int score2 = GetOpportunityScore(
            company2.GrowthRate,
            company2.ProfitMargin,
            positiveNews2,
            negativeNews2
        );

        // Score Category
        string category1 = GetScoreCategory(score1);
        string category2 = GetScoreCategory(score2);

        // Send data to View
        ViewBag.Company1 = company1;
        ViewBag.Company2 = company2;

        ViewBag.PositiveNews1 = positiveNews1;
        ViewBag.NegativeNews1 = negativeNews1;

        ViewBag.PositiveNews2 = positiveNews2;
        ViewBag.NegativeNews2 = negativeNews2;

        ViewBag.Signal1 = signal1;
        ViewBag.Signal2 = signal2;

        ViewBag.Score1 = score1;
        ViewBag.Score2 = score2;

        ViewBag.Category1 = category1;
        ViewBag.Category2 = category2;

        return View();
    }
    public async Task<IActionResult> Financials(string ticker)
    {
        if (string.IsNullOrWhiteSpace(ticker))
        {
            return Content("Please enter a ticker.");
        }

        ticker = ticker.Trim().ToUpper();

        var company = await _context.Companies
            .FirstOrDefaultAsync(c => c.Ticker == ticker);

        if (company == null)
        {
            return Content("Company not found.");
        }

        await _companyAgent.SaveCompanyFinancialData(ticker);

        return RedirectToAction(
            "Details",
            new { id = company.Id }
        );
    }
}
