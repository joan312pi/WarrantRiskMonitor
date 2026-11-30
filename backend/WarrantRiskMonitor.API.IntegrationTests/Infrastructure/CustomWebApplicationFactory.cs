using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WarrantRiskMonitor.API.IntegrationTests.TestControllers;

namespace WarrantRiskMonitor.API.IntegrationTests.Infrastructure
{
    public class CustomWebApplicationFactory
        : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(
            IWebHostBuilder builder)
        {
            // 1. 指定測試資料庫
            builder.ConfigureAppConfiguration((context, config) =>
            {
                var settings = new Dictionary<string, string?>
                {
                    ["ConnectionStrings:WarrantDB"] =
                        "Server=(localdb)\\ProjectModels;Database=WarrantRiskMonitor_Test;Trusted_Connection=True;TrustServerCertificate=True;"
                };

                config.AddInMemoryCollection(settings);
            });

            // 2. 載入測試專用 Controller
            builder.ConfigureServices(services =>
            {
                services
                    .AddControllers()
                    .AddApplicationPart(
                        typeof(TestExceptionController).Assembly
                    );
            });
        }
    }
}