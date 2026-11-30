using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace WarrantRiskMonitor.API.IntegrationTests.Infrastructure
{
    public class CustomWebApplicationFactory
        : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(
            IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((context, config) =>
            {
                var settings = new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] =
                        "Server=(localdb)\\ProjectModels;Database=WarrantRiskMonitor_Test;Trusted_Connection=True;TrustServerCertificate=True;"
                };

                config.AddInMemoryCollection(settings);
            });
        }
    }
}