using Microsoft.AspNetCore.Mvc;
using UrlShortener.Services.Interface;

namespace UrlShortener.Controllers
{
    [ApiController]
    public class RedirectController : ControllerBase
    {
        private readonly IShortenService _shortenService;

        public RedirectController(IShortenService shortenService)
        {
            _shortenService = shortenService;
        }

        [HttpGet("/{shortcode}")]
        public async Task<IActionResult> RedirectToOriginalUrl(string shortcode)
        {
            try
            {
                var urlModel = await _shortenService.GetByShortcode(shortcode);
                if(urlModel == null)
                {
                    return NotFound();
                }
                await _shortenService.IncrementClickCount(urlModel.Id);
                return Redirect(urlModel.OriginaUrl);
            }
            catch (EntryPointNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
