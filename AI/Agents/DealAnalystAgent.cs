
using Mergance.Models;

namespace Mergance.AI.Agents
{
    public class DealAnalystAgent
    {
        // Existing company-level analysis
        public string BuildAnalysisPrompt(
            Company company,
            FinancialData financialData,
            List<News> news,
            List<string> risks)
        {
            string prompt = $"""
                You are an M&A deal analysis assistant.

                Analyze the following company using only the provided information.

                COMPANY
                Name: {company.Name}
                Ticker: {company.Ticker}
                Industry: {company.Industry}
                Country: {company.Country}
                Description: {company.Description}

                FINANCIAL DATA
                Revenue: {financialData.Revenue}
                Profit: {financialData.Profit}
                Debt: {financialData.Debt}
                Cash: {financialData.Cash}
                Growth Rate: {financialData.GrowthRate}%
                Profit Margin: {financialData.ProfitMargin}%

                NEWS
                """;

            foreach (var item in news)
            {
                prompt += $"""
                    
                    - {item.Title}
                      Signal: {item.Signal}
                    """;
            }

            prompt += """

                IDENTIFIED RISKS
                """;

            foreach (var risk in risks)
            {
                prompt += $"""

                    - {risk}
                    """;
            }

            prompt += """

                Provide the analysis in these sections:

                1. Company Overview
                2. Financial Analysis
                3. News Analysis
                4. Key Risks
                5. Opportunities
                6. Important Questions
                7. Overall Deal Assessment

                Do not invent information.
                Do not provide investment advice.
                Clearly mention when information is unavailable.
                """;

            return prompt;
        }


        // New deal-level analysis
        public string BuildDealAnalysisPrompt(
            Deal deal,
            List<Company> companies,
            Dictionary<int, int> scores,
            Dictionary<int, string> signals,
            Dictionary<int, string> categories,
            Dictionary<int, int> positiveNews,
            Dictionary<int, int> negativeNews)
        {
            string prompt = $"""
                You are an M&A deal analysis assistant.

                Analyze the following deal and its target companies.

                Use only the information provided below.

                Do not invent financial information.
                Do not invent company information.
                Do not provide investment advice.

                DEAL
                Deal Name: {deal.DealName}
                Deal Type: {deal.DealType}
                Industry: {deal.Industry}
                Description: {deal.Description}

                TARGET COMPANIES
                """;

            foreach (var company in companies)
            {
                prompt += $"""

                    COMPANY
                    Name: {company.Name}
                    Ticker: {company.Ticker}
                    Industry: {company.Industry}
                    Country: {company.Country}

                    FINANCIAL DATA
                    Revenue: {company.Revenue}
                    Profit: {company.Profit}
                    Debt: {company.Debt}
                    Cash: {company.Cash}
                    Growth Rate: {company.GrowthRate}%
                    Profit Margin: {company.ProfitMargin}%

                    DEAL SCREENING
                    Score: {scores[company.Id]}/100
                    Signal: {signals[company.Id]}
                    Category: {categories[company.Id]}

                    NEWS
                    Positive News: {positiveNews[company.Id]}
                    Negative News: {negativeNews[company.Id]}
                    """;
            }

            prompt += """

                Analyze the deal using these sections:

                1. Deal Overview
                2. Target Company Comparison
                3. Financial Comparison
                4. News Comparison
                5. Key Risks
                6. Opportunities
                7. Strongest Target
                8. Target Requiring Further Investigation
                9. Important Questions
                10. Overall Deal Assessment

                When identifying the strongest target, explain the
                reasoning using the provided financial data, news
                information, and screening score.

                When identifying risks, only use information supported
                by the provided data.

                If information is unavailable, clearly state that it
                is unavailable.

                The screening score is a project-defined analytical
                signal and should not be treated as a guaranteed
                investment recommendation.

                Keep the explanation clear and easy to understand.
                """;

            return prompt;
        }
    }
}
