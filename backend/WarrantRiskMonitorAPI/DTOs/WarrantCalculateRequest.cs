namespace WarrantRiskMonitor.API.DTOs
{
    public class WarrantCalculateRequest
    {
        // 權證代號
        public string Warrant_ID { get; set; } = string.Empty;

        // 標的股票目前價格
        public decimal Market_Price { get; set; }
    }
}