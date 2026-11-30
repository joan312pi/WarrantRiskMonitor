
using System.Net;
using WarrantRiskMonitor.API.IntegrationTests.Infrastructure;
using System.Net.Http.Json;
using System.Text.Json;

namespace WarrantRiskMonitor.API.IntegrationTests.Tests
{
    public class WarrantApiTests
        : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public WarrantApiTests(
            CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }


        [Fact]
        public async Task GetWarrant_ShouldReturnWarrantList()
        {
            // Act：呼叫權證清單 API
            var response = await _client.GetAsync(
                "/api/Warrant",
                TestContext.Current.CancellationToken
            );

            // Assert：確認 HTTP 狀態碼
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            // 讀取 JSON 回應
            var content = await response.Content.ReadAsStringAsync(
                TestContext.Current.CancellationToken
            );

            // 確認回傳內容不是空字串
            Assert.False(string.IsNullOrWhiteSpace(content));

            // 解析 JSON
            using var document = System.Text.Json.JsonDocument.Parse(content);

            var root = document.RootElement;

            // 確認分頁欄位存在
            Assert.True(root.TryGetProperty("totalCount", out _));
            Assert.True(root.TryGetProperty("currentPage", out _));
            Assert.True(root.TryGetProperty("pageSize", out _));
            Assert.True(root.TryGetProperty("totalPages", out _));
            Assert.True(root.TryGetProperty("data", out var data));

            // 確認權證資料陣列不是空的
            Assert.True(data.GetArrayLength() > 0);
        }


        [Fact]
        public async Task GetWarrant_WithKeyword_ShouldReturnMatchingWarrant()
        {
            // Act
            var response = await _client.GetAsync(
                "/api/Warrant?keyword=W00002C",
                TestContext.Current.CancellationToken
            );

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync(
                TestContext.Current.CancellationToken
            );

            using var document = System.Text.Json.JsonDocument.Parse(content);

            var data = document.RootElement.GetProperty("data");

            Assert.NotEmpty(data.EnumerateArray());

            foreach (var item in data.EnumerateArray())
            {
                Assert.Contains(
                    "W00002C",
                    item.GetProperty("warrant_ID").GetString() ?? ""
                );
            }
        }

        [Fact]
        public async Task GetWarrant_WithPageParameters_ShouldReturnCorrectPagination()
        {
            // Act
            var response = await _client.GetAsync(
                "/api/Warrant?page=2&pageSize=20",
                TestContext.Current.CancellationToken
            );

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync(
                TestContext.Current.CancellationToken
            );

            using var document = System.Text.Json.JsonDocument.Parse(content);

            var root = document.RootElement;

            Assert.Equal(2, root.GetProperty("currentPage").GetInt32());
            Assert.Equal(20, root.GetProperty("pageSize").GetInt32());
            Assert.Equal(20, root.GetProperty("data").GetArrayLength());
        }

        [Fact]
        public async Task CalculateWarrant_ShouldReturnCorrectResult()
        {
            var request = new
            {
                Warrant_ID = "W00002C",
                Market_Price = 120
            };

            var response = await _client.PostAsJsonAsync(
                "/api/Warrant/calculate",
                request,
                TestContext.Current.CancellationToken
            );

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var json = await response.Content.ReadFromJsonAsync<JsonElement>(
                TestContext.Current.CancellationToken
            );

            Assert.Equal("W00002C", json.GetProperty("warrant_ID").GetString());

            Assert.Equal(9m, json.GetProperty("theory_Price").GetDecimal());

            Assert.Equal(0.8m, json.GetProperty("delta").GetDecimal());

            Assert.Equal(360m, json.GetProperty("hedge_Qty").GetDecimal());
        }

        [Fact]
        public async Task CalculateWarrant_ShouldReturnNotFound()
        {
            var request = new
            {
                Warrant_ID = "W99999C",
                Market_Price = 120
            };

            var response = await _client.PostAsJsonAsync(
                "/api/Warrant/calculate",
                request,
                TestContext.Current.CancellationToken
            );

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public async Task CalculateWarrant_ShouldReturnBadRequest(
    decimal marketPrice)
        {
            var request = new
            {
                Warrant_ID = "W00002C",
                Market_Price = marketPrice
            };

            var response = await _client.PostAsJsonAsync(
                "/api/Warrant/calculate",
                request,
                TestContext.Current.CancellationToken
            );

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task SaveTrial_ShouldReturnSuccess()
        {
            var request = new
            {
                Warrant_ID = "W00002C",
                Market_Price = 120
            };

            var response = await _client.PostAsJsonAsync(
                "/api/Warrant/save-trial",
                request,
                TestContext.Current.CancellationToken
            );

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var json = await response.Content.ReadFromJsonAsync<JsonElement>(
                TestContext.Current.CancellationToken
            );

            Assert.True(json.GetProperty("log_ID").GetInt32() > 0);

            Assert.Equal("W00002C", json.GetProperty("warrant_ID").GetString());

            Assert.Equal(9m, json.GetProperty("theory_Price").GetDecimal());

            Assert.Equal(360m, json.GetProperty("hedge_Qty").GetDecimal());
        }


        [Fact]
        public async Task GetWarrantHistory_ShouldReturnHistory()
        {
            var response = await _client.GetAsync(
                "/api/Warrant/W00002C/history",
                TestContext.Current.CancellationToken
            );

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var json = await response.Content.ReadFromJsonAsync<JsonElement>(
                TestContext.Current.CancellationToken
            );

            Assert.True(json.GetProperty("totalCount").GetInt32() > 0);

            var data = json.GetProperty("data");

            Assert.NotEmpty(data.EnumerateArray());
        }

        [Fact]
        public async Task GetWarrantHistory_ShouldReturnMaximum10Records()
        {
            var response = await _client.GetAsync(
                "/api/Warrant/W00002C/history",
                TestContext.Current.CancellationToken
            );

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var json = await response.Content.ReadFromJsonAsync<JsonElement>(
                TestContext.Current.CancellationToken
            );

            var data = json.GetProperty("data");

            Assert.True(data.GetArrayLength() <= 10);
        }

        [Fact]
        public async Task GetWarrantHistory_ShouldBeOrderedByNewestFirst()
        {
            var response = await _client.GetAsync(
                "/api/Warrant/W00002C/history",
                TestContext.Current.CancellationToken
            );

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var json = await response.Content.ReadFromJsonAsync<JsonElement>(
                TestContext.Current.CancellationToken
            );

            var data = json.GetProperty("data");

            var records = data.EnumerateArray()
                .Select(x => x.GetProperty("created_Time").GetDateTime())
                .ToList();

            for (int i = 0; i < records.Count - 1; i++)
            {
                Assert.True(records[i] >= records[i + 1]);
            }
        }

        [Fact]
        public async Task GetWarrantHistory_ShouldReturnNotFound()
        {
            var response = await _client.GetAsync(
                "/api/Warrant/W99999C/history",
                TestContext.Current.CancellationToken
            );

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetWarrant_ShouldReturnBadRequest_WhenKeywordTooLong()
        {
            var keyword = "WARRANT12345";

            var response = await _client.GetAsync(
                $"/api/Warrant?keyword={keyword}",
                TestContext.Current.CancellationToken
            );

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task GetWarrantHistory_ShouldReturnNotFound_WhenWarrantDoesNotExist()
        {
            var response = await _client.GetAsync(
                "/api/Warrant/W99999C/history",
                TestContext.Current.CancellationToken
            );

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task TestException_ShouldReturnInternalServerError()
        {
            var response = await _client.GetAsync(
                "/api/test-exception",
                TestContext.Current.CancellationToken
            );

            Assert.Equal(
                HttpStatusCode.InternalServerError,
                response.StatusCode
            );

            var json = await response.Content.ReadFromJsonAsync<JsonElement>(
                TestContext.Current.CancellationToken
            );

            Assert.Equal(
                "系統發生未預期錯誤，請稍後再試",
                json.GetProperty("message").GetString()
            );

            Assert.DoesNotContain(
                "測試用內部錯誤資訊",
                json.ToString()
            );
        }


    }
}
