using Microsoft.AspNetCore.Mvc;
using Training.Models;
using Training.Services;
using UrlShortener.Models;
using UrlShortener.Services.Interface;

[ApiController]
[Route("[controller]")]
public class Shorten : ControllerBase
{
    private readonly IShortenService _shortenService;

    public Shorten(IShortenService shortenService)
    {
        _shortenService = shortenService;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UrlModel>> GetById(int id)
    {
        var url = await _shortenService.GetById(id);

        if (url == null)
        {
            return NotFound(new { error = "URL not found" });
        }

        return Ok(url);
    }

    [HttpGet("GetByShortCode/{shortcode}")]
    public async Task<ActionResult<string>> GetByShortCode(string shortcode)
    {
        
        var shortCode = await _shortenService.GetByShortcode(shortcode);

        if (shortCode == null)
        {
            return NotFound(new { error = "ShortCode not found" }); 
        }
        return Ok(shortCode);
    }


    [HttpPost]
    public async Task<ActionResult<UrlResponse>> CreateShortUrl([FromBody] CreateUrlRequest request)
    {
        var result = await _shortenService.CreateShortUrl(request.Url);

        var response = new UrlResponse
        {
            Id = result.Id,
            OriginaUrl = result.OriginaUrl,
            ShortCode = result.ShortCode,
            ClickCount = result.ClickCount,
            ShortUrl = $"{ Request.Scheme}://{Request.Host}/{result.ShortCode}"
        };

        return Ok(response);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteUrl(int id)
    {
        var deleted = await _shortenService.DeleteUrl(id);
        if (!deleted)
        {
            return NotFound(new { error = "URL not found" });
        }
        return Ok(new { message = "URL deleted successfully" });

    }
}
