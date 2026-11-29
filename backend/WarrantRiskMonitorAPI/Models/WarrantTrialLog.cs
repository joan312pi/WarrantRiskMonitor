namespace WarrantRiskMonitor.API.Models
{
    public class WarrantTrialLog
    {
        public int Log_ID { get; set; }

        public string Warrant_ID { get; set; } = string.Empty;

        public decimal Market_Price { get; set; }

        public decimal Theory_Price { get; set; }

        public decimal Hedge_Qty { get; set; }

        public DateTime Created_Time { get; set; }
    }
}
