using Microsoft.AspNetCore.Mvc;

namespace WarrantRiskMonitor.API.IntegrationTests.TestControllers
{
    [ApiController]
    [Route("api/test-exception")]
    public class TestExceptionController : ControllerBase
    {
        [HttpGet]
        public IActionResult ThrowException()
        {
            throw new Exception("測試用內部錯誤資訊");
        }
    }
}