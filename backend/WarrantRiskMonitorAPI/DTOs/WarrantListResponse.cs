namespace WarrantRiskMonitor.API.DTOs
{
    public class WarrantListResponse
    {
        public string Warrant_ID { get; set; } = string.Empty;

        public decimal Strike_Price { get; set; }

        public decimal Conversion_Ratio { get; set; }

        public string Warrant_Type { get; set; } = string.Empty;

        public int Position_Qty { get; set; }
    }
}