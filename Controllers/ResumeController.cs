using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ResumeAnalyzerAI.Services;

namespace ResumeAnalyzerAI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResumeController : ControllerBase
    {
        private readonly SkillAnalyzer _analyzer = new();

        [HttpPost("analyze")]
        public async Task<IActionResult> Analyze(IFormFile file, string targetRole)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Please upload a resume file.");

            string text;
            using (var reader = new StreamReader(file.OpenReadStream()))
            {
                text = await reader.ReadToEndAsync();
            }

            var result = _analyzer.Analyze(text, targetRole);
            return Ok(result);
        }
    }
}
