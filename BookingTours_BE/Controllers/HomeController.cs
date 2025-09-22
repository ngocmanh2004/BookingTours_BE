using Microsoft.AspNetCore.Mvc;

namespace BookingTours_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HomeController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetWelcome()
        {
            return Ok(new
            {
                message = "Chào mừng bạn đến với API Booking Tours!",
                version = "1.0.0",
                author = "Nhóm 6"
            });
        }

        [HttpGet("features")]
        public IActionResult GetFeatures()
        {
            var features = new List<string>
            {
                "Tìm kiếm và đặt tour online",
                "Thanh toán trực tuyến",
                "Quản lý booking",
                "Quản lý danh sách tour",
                "Thống kê doanh thu"
            };

            return Ok(features);
        }
    }
}
