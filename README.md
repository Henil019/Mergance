# Mergance AI
### AI-Powered Public Company Analysis Platform

Mergance AI is an AI-powered platform designed to analyze publicly traded companies in the United States. It combines financial data, market news, investor intelligence, and AI-driven analysis to generate meaningful business insights and support informed investment research.

The platform uses multiple specialized AI agents to evaluate different aspects of a company, helping users understand its financial performance, market position, potential risks, and growth opportunities.

## Key Features

- Company Financial Analysis: Analyze revenue, profit, debt, cash flow, growth, and profit margins.
- Investor Intelligence: Explore company investors, funders, investment activities, and portfolio relationships.
- Market News Analysis: Gather company-related news and evaluate market sentiment.
- Risk Assessment: Identify potential business and financial risks using AI-driven analysis.
- Growth Opportunities: Evaluate company performance and identify potential opportunities.
- AI-Powered Insights: Generate comprehensive company analysis using specialized AI agents.

## AI Agents

| AI Agent | Responsibility |
|---|---|
| Financial Analyst | Evaluates financial performance and key metrics. |
| News Analyst | Analyzes company-related news and sentiment. |
| Risk Analyst | Identifies potential financial and business risks. |
| Deal Analyst | Evaluates company opportunities and generates insights. |

## Technology Stack

### Backend
- C#
- ASP.NET Core MVC
- Entity Framework Core

### Database
- Microsoft SQL Server

### Artificial Intelligence
- Llama 3.1
- Ollama
- AI Agents

### Data Sources
- SEC EDGAR API
- Yahoo Finance RSS News Feed

### Frontend
- HTML
- CSS
- Bootstrap
- JavaScript

## Getting Started

### Prerequisites

- Visual Studio
- .NET SDK (compatible with the project)
- SQL Server
- Ollama

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/YOUR-USERNAME/Mergance-AI.git
   ```

2. Open the solution in Visual Studio.

3. Configure your SQL Server connection string in `appsettings.json`.

4. Install and configure Ollama.

5. Pull the Llama 3.1 model:

   ```bash
   ollama pull llama3.1:8b
   ```

6. Start Ollama and ensure it is accessible locally.

7. Apply Entity Framework migrations:

   ```bash
   dotnet ef database update
   ```

8. Run the application:

   ```bash
   dotnet run
   ```

## Project Objective

The objective of Mergance AI is to make public company research more accessible by bringing financial analysis, investor intelligence, market news, and AI-powered insights together in one platform.

Rather than looking at financial numbers alone, Mergance AI aims to provide a broader understanding of companies, their investors, business activities, risks, and growth potential.

## Developer

Henil M. Patel

M.Sc. Information Technology Student

---

Built with ASP.NET Core, C#, SQL Server, and Generative AI.
