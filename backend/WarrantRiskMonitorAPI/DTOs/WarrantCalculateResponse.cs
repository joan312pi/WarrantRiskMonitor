namespace WarrantRiskMonitor.API.DTOs
{
    public class WarrantCalculateResponse
    {
        // 權證代號
        public string Warrant_ID { get; set; } = string.Empty;

        // 權證類型
        public string Warrant_Type { get; set; } = string.Empty;

        // 履約價
        public decimal Strike_Price { get; set; }

        // 標的股票價格
        public decimal Market_Price { get; set; }

        // 轉換比例
        public decimal Conversion_Ratio { get; set; }

        // 持倉數量
        public int Position_Qty { get; set; }

        // 理論價格
        public decimal Theory_Price { get; set; }

        // Delta
        public decimal Delta { get; set; }

        // 建議避險數量
        public decimal Hedge_Qty { get; set; }
    }
}