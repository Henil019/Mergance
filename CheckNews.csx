using System;
using System.Linq;
using CompanyAnalysis.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IO;

var builder = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json");

var configuration = builder.Build();
var connectionString = configuration.GetConnectionString("DefaultConnection");

var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
optionsBuilder.UseSqlServer(connectionString);

using (var db = new ApplicationDbContext(optionsBuilder.Options))
{
    var news = db.News.Take(15).ToList();
    Console.WriteLine("News Count: " + news.Count);
    foreach (var n in news)
    {
        Console.WriteLine($"ID: {n.Id}, Signal: '{n.Signal}', Title: '{n.Title}'");
    }
}
