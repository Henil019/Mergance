namespace Mergance.Models
{
    public class Company
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Ticker { get; set; }

        public string Industry { get; set; }

        public string Country { get; set; }

        public string Description { get; set; }

        public string Website { get; set; }

        public decimal Revenue { get; set; }

        public decimal Profit { get; set; }

        public decimal Debt { get; set; }

        public decimal Cash { get; set; }

        public decimal GrowthRate { get; set; }

        public decimal ProfitMargin { get; set; }
    }
}
