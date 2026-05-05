using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using IPS.BusinessService.Services;

namespace IPS.WebAdmin.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImageCompareController : ControllerBase
    {
        private readonly ImageCompareService _imageCompareService;

        public ImageCompareController(ImageCompareService imageCompareService)
        {
            _imageCompareService = imageCompareService;
        }

        [HttpPost("phash")]
        public async Task<IActionResult> ComparePhash([FromForm] IFormFile file1, [FromForm] IFormFile file2)
        {
            var result = await _imageCompareService.ComparePhashAsync(file1, file2);
            return Content(result, "application/json");
        }

        [HttpPost("orb")]
        public async Task<IActionResult> CompareOrb([FromForm] IFormFile file1, [FromForm] IFormFile file2)
        {
            var result = await _imageCompareService.CompareOrbAsync(file1, file2);
            return Content(result, "application/json");
        }
    }
}
