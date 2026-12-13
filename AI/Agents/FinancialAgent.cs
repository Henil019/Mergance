using Mergance.AI.Tools;
using Mergance.Models;

namespace Mergance.AI.Agents
{
    public class FinancialAgent
    {
        private readonly SecFinancialTool _secTool;

        public FinancialAgent(SecFinancialTool secTool)
        {
            _secTool = secTool;
        }

        public async Task<FinancialData?> AnalyzeFinancials(string ticker)
        {
            if (string.IsNullOrWhiteSpace(ticker))
                return null;

            ticker = ticker.Trim().ToUpper();

            // Get financial data from SEC
            var financialData = await _secTool.GetFinancialData(ticker);

            return financialData;
        }
    }
}
