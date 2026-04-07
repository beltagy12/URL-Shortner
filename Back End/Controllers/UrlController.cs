using Microsoft.AspNetCore.Mvc;
using DVLD_DataAccess.BLL;
using DVLD_DataAccess.Models;

namespace DVLD_DataAccess.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UrlController : ControllerBase
    {
        private UrlManager manager = new UrlManager();

        [HttpPost("shorten")]
        public IActionResult Shorten([FromBody] UrlRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.longUrl))
                return BadRequest(new { Error = "الرابط مطلوب" });

            try
            {
                string shortCode = manager.CreateOrGetShortUrl(request.longUrl);
                string shortUrl = $"{Request.Scheme}://{Request.Host}/api/Url/{shortCode}";
                return Ok(new { ShortUrl = shortUrl });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }

        [HttpGet("{shortCode}")]
        public IActionResult RedirectToUrl(string shortCode)
        {
            try
            {
                string longUrl = manager.GetLongUrl(shortCode);

                if (longUrl == null)
                    return NotFound(new { error = "الكود غير موجود" });

                // تسجيل الكليك في الداتا بيز قبل التحويل
                manager.RecordClick(shortCode);

                return Redirect(longUrl);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}