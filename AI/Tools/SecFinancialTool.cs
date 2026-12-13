
using System.Text.Json;
using Mergance.Models;

namespace Mergance.AI.Tools
{
    public class SecFinancialTool
    {
        public async Task<FinancialData?> GetFinancialData(string ticker)
        {
            HttpClient client = new HttpClient();

            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "Mergance/1.0 (henilpatel0401@gmail.com)"
            );

            if (string.IsNullOrWhiteSpace(ticker))
                return null;

            ticker = ticker.Trim().ToUpper();

            // ============================================
            // 1. Find CIK
            // ============================================

            string tickerUrl =
                "https://www.sec.gov/files/company_tickers.json";

            string tickerData =
                await client.GetStringAsync(tickerUrl);

            using JsonDocument tickerJson =
                JsonDocument.Parse(tickerData);

            string cik = "";

            foreach (var company in tickerJson.RootElement.EnumerateObject())
            {
                string? companyTicker =
                    company.Value
                        .GetProperty("ticker")
                        .GetString();

                if (companyTicker != null &&
                    companyTicker.ToUpper() == ticker)
                {
                    cik =
                        company.Value
                            .GetProperty("cik_str")
                            .GetInt64()
                            .ToString("D10");

                    break;
                }
            }

            if (cik == "")
                return null;

            // ============================================
            // 2. Get SEC Company Facts
            // ============================================

            string companyUrl =
                "https://data.sec.gov/api/xbrl/companyfacts/CIK" +
                cik +
                ".json";

            string companyData =
                await client.GetStringAsync(companyUrl);

            using JsonDocument companyJson =
                JsonDocument.Parse(companyData);

            var usGaap =
                companyJson.RootElement
                    .GetProperty("facts")
                    .GetProperty("us-gaap");

            // ============================================
            // 3. Find Revenue
            // ============================================

            JsonElement revenue;

            if (!usGaap.TryGetProperty(
                "RevenueFromContractWithCustomerExcludingAssessedTax",
                out revenue))
            {
                if (!usGaap.TryGetProperty(
                    "Revenues",
                    out revenue))
                {
                    return null;
                }
            }

            var revenueUnits =
                revenue.GetProperty("units");

            JsonElement revenueUsd;

            if (!revenueUnits.TryGetProperty("USD", out revenueUsd))
                return null;

            // ============================================
            // 4. Find Profit
            // ============================================

            JsonElement profit;

            if (!usGaap.TryGetProperty(
                "NetIncomeLoss",
                out profit))
            {
                return null;
            }

            var profitUnits =
                profit.GetProperty("units");

            JsonElement profitUsd;

            if (!profitUnits.TryGetProperty("USD", out profitUsd))
                return null;

            // ============================================
            // 5. Get Debt
            // ============================================

            decimal debtValue = 0;

            if (usGaap.TryGetProperty(
                "LongTermDebtNoncurrent",
                out JsonElement debtElement))
            {
                if (debtElement.TryGetProperty(
                    "units",
                    out JsonElement debtUnits))
                {
                    if (debtUnits.TryGetProperty(
                        "USD",
                        out JsonElement debt))
                    {
                        DateTime debtDate = DateTime.MinValue;

                        foreach (var item in debt.EnumerateArray())
                        {
                            if (!item.TryGetProperty(
                                "end",
                                out JsonElement endElement))
                                continue;

                            DateTime date =
                                DateTime.Parse(
                                    endElement.GetString()!);

                            if (date > debtDate)
                            {
                                debtDate = date;

                                if (item.TryGetProperty(
                                    "val",
                                    out JsonElement valueElement))
                                {
                                    debtValue =
                                        valueElement.GetDecimal();
                                }
                            }
                        }
                    }
                }
            }

            // ============================================
            // 6. Get Cash
            // ============================================

            decimal cashValue = 0;

            if (usGaap.TryGetProperty(
                "CashAndCashEquivalentsAtCarryingValue",
                out JsonElement cashElement))
            {
                if (cashElement.TryGetProperty(
                    "units",
                    out JsonElement cashUnits))
                {
                    if (cashUnits.TryGetProperty(
                        "USD",
                        out JsonElement cash))
                    {
                        DateTime cashDate = DateTime.MinValue;

                        foreach (var item in cash.EnumerateArray())
                        {
                            if (!item.TryGetProperty(
                                "end",
                                out JsonElement endElement))
                                continue;

                            DateTime date =
                                DateTime.Parse(
                                    endElement.GetString()!);

                            if (date > cashDate)
                            {
                                cashDate = date;

                                if (item.TryGetProperty(
                                    "val",
                                    out JsonElement valueElement))
                                {
                                    cashValue =
                                        valueElement.GetDecimal();
                                }
                            }
                        }
                    }
                }
            }

            // ============================================
            // 7. Latest Annual Revenue
            // ============================================

            decimal revenueValue = 0;

            DateTime revenueDate = DateTime.MinValue;

            foreach (var item in revenueUsd.EnumerateArray())
            {
                if (!item.TryGetProperty(
                    "form",
                    out JsonElement formElement))
                    continue;

                string? form = formElement.GetString();

                if (form != "10-K")
                    continue;

                if (!item.TryGetProperty(
                    "end",
                    out JsonElement endElement))
                    continue;

                DateTime date =
                    DateTime.Parse(endElement.GetString()!);

                if (date > revenueDate)
                {
                    revenueDate = date;

                    if (item.TryGetProperty(
                        "val",
                        out JsonElement valueElement))
                    {
                        revenueValue =
                            valueElement.GetDecimal();
                    }
                }
            }

            // ============================================
            // 8. Previous Annual Revenue
            // ============================================

            decimal previousRevenue = 0;

            DateTime previousRevenueDate = DateTime.MinValue;

            foreach (var item in revenueUsd.EnumerateArray())
            {
                if (!item.TryGetProperty(
                    "form",
                    out JsonElement formElement))
                    continue;

                string? form = formElement.GetString();

                if (form != "10-K")
                    continue;

                if (!item.TryGetProperty(
                    "end",
                    out JsonElement endElement))
                    continue;

                DateTime date =
                    DateTime.Parse(endElement.GetString()!);

                if (date < revenueDate &&
                    date > previousRevenueDate)
                {
                    previousRevenueDate = date;

                    if (item.TryGetProperty(
                        "val",
                        out JsonElement valueElement))
                    {
                        previousRevenue =
                            valueElement.GetDecimal();
                    }
                }
            }

            // ============================================
            // 9. Latest Annual Profit
            // ============================================

            decimal profitValue = 0;

            DateTime profitDate = DateTime.MinValue;

            foreach (var item in profitUsd.EnumerateArray())
            {
                if (!item.TryGetProperty(
                    "form",
                    out JsonElement formElement))
                    continue;

                string? form = formElement.GetString();

                if (form != "10-K")
                    continue;

                if (!item.TryGetProperty(
                    "end",
                    out JsonElement endElement))
                    continue;

                DateTime date =
                    DateTime.Parse(endElement.GetString()!);

                if (date > profitDate)
                {
                    profitDate = date;

                    if (item.TryGetProperty(
                        "val",
                        out JsonElement valueElement))
                    {
                        profitValue =
                            valueElement.GetDecimal();
                    }
                }
            }

            // ============================================
            // 10. Calculate Growth
            // ============================================

            decimal growthRate = 0;

            if (previousRevenue > 0)
            {
                growthRate =
                    ((revenueValue - previousRevenue)
                    / previousRevenue) * 100;
            }

            // ============================================
            // 11. Calculate Profit Margin
            // ============================================

            decimal profitMargin = 0;

            if (revenueValue > 0)
            {
                profitMargin =
                    (profitValue / revenueValue) * 100;
            }

            // ============================================
            // 12. Return Financial Data
            // ============================================

            return new FinancialData
            {
                Ticker = ticker,
                Cik = cik,

                Revenue = revenueValue,
                Profit = profitValue,
                Debt = debtValue,
                Cash = cashValue,

                GrowthRate =
                    Math.Round(growthRate, 2),

                ProfitMargin =
                    Math.Round(profitMargin, 2)
            };
        }
    }
}

