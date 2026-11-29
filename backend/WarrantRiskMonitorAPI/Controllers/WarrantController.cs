using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarrantRiskMonitor.API.Data;
using WarrantRiskMonitor.API.DTOs;
using WarrantRiskMonitor.API.Models;
using WarrantRiskMonitor.API.Services;

namespace WarrantRiskMonitor.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WarrantController : ControllerBase
    {
        private readonly WarrantDbContext _context;
        private readonly WarrantCalculationService _calculationService;

        // 建構子：注入 DbContext 與 Calculation Service
        public WarrantController(
            WarrantDbContext context,
            WarrantCalculationService calculationService)
        {
            _context = context;
            _calculationService = calculationService;
        }

        // GET: api/Warrant
        // 查詢權證清單
        [HttpGet]
        public async Task<IActionResult> GetWarrantList(
            string? keyword = null,
            int page = 1,
            int pageSize = 20)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var query = _context.Warrant_Master.AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(x =>
                    x.Warrant_ID.Contains(keyword));
            }

            var totalCount = await query.CountAsync();

            var data = await query
                .OrderBy(x => x.Warrant_ID)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                TotalCount = totalCount,
                CurrentPage = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(
                    (double)totalCount / pageSize),
                Data = data
            });
        }

        // POST: api/Warrant/calculate
        // 計算權證理論價格與避險數量
        [HttpPost("calculate")]
        public async Task<IActionResult> CalculateWarrant(
            [FromBody] WarrantCalculateRequest request)
        {
            // 1. 驗證輸入的股票價格
            if (request.Market_Price <= 0)
            {
                return BadRequest(new
                {
                    Message = "標的股票價格必須大於 0"
                });
            }

            // 2. 查詢資料庫中的權證
            var warrant = await _context.Warrant_Master
                .FirstOrDefaultAsync(x =>
                    x.Warrant_ID == request.Warrant_ID);

            // 3. 若找不到權證，回傳 404
            if (warrant == null)
            {
                return NotFound(new
                {
                    Message = "查無此權證資料"
                });
            }

            // 4. 呼叫 Service 執行計算
            var result = _calculationService.Calculate(
                warrant,
                request.Market_Price);

            // 5. 回傳計算結果
            return Ok(result);
        }

        // POST: api/Warrant/save-trial
        // 計算並儲存試算紀錄
        [HttpPost("save-trial")]
        public async Task<IActionResult> SaveTrial(
            [FromBody] WarrantCalculateRequest request)
        {
            // 1. 驗證股價
            if (request.Market_Price <= 0)
            {
                return BadRequest(new
                {
                    Message = "標的股票價格必須大於 0"
                });
            }

            // 2. 查詢權證資料
            var warrant = await _context.Warrant_Master
                .FirstOrDefaultAsync(x =>
                    x.Warrant_ID == request.Warrant_ID);

            // 3. 找不到權證
            if (warrant == null)
            {
                return NotFound(new
                {
                    Message = "查無此權證資料"
                });
            }

            // 4. 呼叫 Service 重新計算
            var result = _calculationService.Calculate(
                warrant,
                request.Market_Price);

            // 5. 建立試算紀錄 Entity
            var trialLog = new WarrantTrialLog
            {
                Warrant_ID = result.Warrant_ID,
                Market_Price = result.Market_Price,
                Theory_Price = result.Theory_Price,
                Hedge_Qty = result.Hedge_Qty
            };

            // 6. 新增資料至 DbContext
            _context.Warrant_Trial_Log.Add(trialLog);

            // 7. 寫入 SQL Server
            await _context.SaveChangesAsync();

            // 8. 回傳儲存結果
            return Ok(new
            {
                Message = "試算紀錄儲存成功",
                Log_ID = trialLog.Log_ID,
                Warrant_ID = trialLog.Warrant_ID,
                Market_Price = trialLog.Market_Price,
                Theory_Price = trialLog.Theory_Price,
                Hedge_Qty = trialLog.Hedge_Qty,
                Created_Time = trialLog.Created_Time
            });
        }

        // GET: api/Warrant/{id}/history
        // 查詢指定權證最近 10 筆試算紀錄
        [HttpGet("{id}/history")]
        public async Task<IActionResult> GetWarrantHistory(string id)
        {
            // 1. 檢查權證是否存在
            var warrantExists = await _context.Warrant_Master
                .AnyAsync(x => x.Warrant_ID == id);

            if (!warrantExists)
            {
                return NotFound(new
                {
                    Message = "查無此權證資料"
                });
            }

            // 2. 查詢最近 10 筆歷史紀錄
            var history = await _context.Warrant_Trial_Log
                .Where(x => x.Warrant_ID == id)
                .OrderByDescending(x => x.Created_Time)
                .ThenByDescending(x => x.Log_ID)
                .Take(10)
                .Select(x => new
                {
                    x.Log_ID,
                    x.Warrant_ID,
                    x.Market_Price,
                    x.Theory_Price,
                    x.Hedge_Qty,
                    x.Created_Time
                })
                .ToListAsync();

            // 3. 回傳結果
            return Ok(new
            {
                Warrant_ID = id,
                TotalCount = history.Count,
                Data = history
            });
        }

    }
}