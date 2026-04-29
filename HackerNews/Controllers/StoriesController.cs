using HackerNews.Services;
using Microsoft.AspNetCore.Mvc;

namespace HackerNews.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StoriesController : ControllerBase
    {
        private readonly IHackerNewsService _hackerNewsService;
        private readonly ILogger<StoriesController> _logger;

        public StoriesController(IHackerNewsService hackerNewsService, ILogger<StoriesController> logger)
        {
            _hackerNewsService = hackerNewsService;
            _logger = logger;
        }

        [HttpGet("best/{n}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetBestStories([FromRoute] int n)
        {
            if (n <= 0)
            {
                return BadRequest(new { error = "Parameter 'n' must be greater than zero." });
            }

            if (n > 500)
            {
                return BadRequest(new { error = "Parameter 'n' cannot exceed 500." });
            }

            try
            {
                var stories = await _hackerNewsService.GetBestStoriesAsync(n);
                return Ok(stories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing request for best {Count} stories", n);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { error = "Error fetching stories. Please try again later." });
            }
        }
    }
}