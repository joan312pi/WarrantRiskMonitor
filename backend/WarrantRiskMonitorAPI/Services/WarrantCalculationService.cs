
using WarrantRiskMonitor.API.DTOs;
using WarrantRiskMonitor.API.Models;

namespace WarrantRiskMonitor.API.Services
{
    public class WarrantCalculationService
    {
        public WarrantCalculateResponse Calculate(
            WarrantMaster warrant,
            decimal marketPrice)
        {
            // 1. 判斷權證類型
            if (warrant.Warrant_Type != "CALL" &&
                warrant.Warrant_Type != "PUT")
            {
                throw new ArgumentException("不支援的權證類型");
            }

            // 2. 計算 Delta
            decimal delta;

            if (warrant.Warrant_Type == "CALL")
            {
                if (marketPrice > warrant.Strike_Price)
                {
                    delta = 0.8m; // 價內
                }
                else if (marketPrice == warrant.Strike_Price)
                {
                    delta = 0.5m; // 價平
                }
                else
                {
                    delta = 0.2m; // 價外
                }
            }
            else // PUT
            {
                if (marketPrice < warrant.Strike_Price)
                {
                    delta = 0.8m; // 價內
                }
                else if (marketPrice == warrant.Strike_Price)
                {
                    delta = 0.5m; // 價平
                }
                else
                {
                    delta = 0.2m; // 價外
                }
            }

            // 3. 計算理論價格
            decimal theoryPrice;

            if (warrant.Warrant_Type == "CALL")
            {
                theoryPrice = Math.Max(
                    0,
                    (marketPrice - warrant.Strike_Price)
                    * warrant.Conversion_Ratio);
            }
            else // PUT
            {
                theoryPrice = Math.Max(
                    0,
                    (warrant.Strike_Price - marketPrice)
                    * warrant.Conversion_Ratio);
            }

            // 4. 計算建議避險數量
            decimal hedgeQty =
                warrant.Position_Qty
                * warrant.Conversion_Ratio
                * delta;

            // 5. 組成回傳 DTO
            return new WarrantCalculateResponse
            {
                Warrant_ID = warrant.Warrant_ID,
                Warrant_Type = warrant.Warrant_Type,
                Strike_Price = warrant.Strike_Price,
                Market_Price = marketPrice,
                Conversion_Ratio = warrant.Conversion_Ratio,
                Position_Qty = warrant.Position_Qty,
                Theory_Price = Math.Round(theoryPrice, 4),
                Delta = delta,
                Hedge_Qty = Math.Round(hedgeQty, 2)
            };
        }
    }
}
