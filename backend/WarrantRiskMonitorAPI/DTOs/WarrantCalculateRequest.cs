using System.ComponentModel.DataAnnotations;

namespace WarrantRiskMonitor.API.DTOs
{
    public class WarrantCalculateRequest
    {
        [Required(ErrorMessage = "請輸入權證代碼")]
        [StringLength(10, ErrorMessage = "權證代碼不可超過 10 個字元")]
        public string Warrant_ID { get; set; } = string.Empty;

        [Range(
            typeof(decimal),
            "0.0001",
            "99999999999999.9999",
            ErrorMessage = "標的股價必須大於 0，且不可超過資料庫欄位範圍"
        )]
        public decimal Market_Price { get; set; }
    }
}