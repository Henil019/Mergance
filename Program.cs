using Microsoft.EntityFrameworkCore;
using Mergance.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseSqlServer(

builder.Configuration.GetConnectionString("DefaultConnection")
    ));


builder.Services.AddHttpClient();

builder.Services.AddHttpClient<Mergance.AI.Agents.CompanyAgent>();
builder.Services.AddScoped<Mergance.AI.Agents.FinancialAgent>();
builder.Services.AddScoped<Mergance.AI.Agents.NewsAgent>();
builder.Services.AddScoped<Mergance.AI.Agents.RiskAgent>();
builder.Services.AddScoped<Mergance.AI.Agents.DealAnalystAgent>();

builder.Services.AddScoped<Mergance.AI.Tools.SecFinancialTool>();
builder.Services.AddScoped<Mergance.AI.Tools.NewsTool>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
