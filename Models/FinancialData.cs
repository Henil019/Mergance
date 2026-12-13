namespace Mergance.Models
{
    public class FinancialData
    {
        public string Ticker { get; set; }

        public string Cik { get; set; }

        public decimal Revenue { get; set; }

        public decimal Profit { get; set; }

        public decimal Debt { get; set; }

        public decimal Cash { get; set; }

        public decimal GrowthRate { get; set; }

        public decimal ProfitMargin { get; set; }
    }
}
