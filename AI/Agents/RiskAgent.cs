using Mergance.Models;

namespace Mergance.AI.Agents
{
    public class RiskAgent
    {
        public List<string> IdentifyRisks(
            FinancialData financialData,
            int positiveNews,
            int negativeNews)
        {
            var risks = new List<string>();

            if (financialData.GrowthRate < 0)
            {
                risks.Add("Negative revenue growth");
            }

            if (financialData.ProfitMargin < 10)
            {
                risks.Add("Low profit margin");
            }

            if (financialData.Debt > financialData.Cash)
            {
                risks.Add("Debt is higher than cash");
            }

            if (negativeNews > positiveNews)
            {
                risks.Add("More negative news than positive news");
            }

            if (risks.Count == 0)
            {
                risks.Add("No major risks identified based on available data");
            }

            return risks;
        }
    }
}
