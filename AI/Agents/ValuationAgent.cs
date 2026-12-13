using Mergance.Models;

namespace Mergance.AI.Agents
{
    public class ValuationAgent
    {
        public decimal CalculateRevenueValuation(
            FinancialData financialData,
            decimal revenueMultiple)
        {
            return financialData.Revenue * revenueMultiple;
        }
    }
}
