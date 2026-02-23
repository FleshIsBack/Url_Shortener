using Training.Models;

namespace UrlShortener.Services.Interface
{
    public interface IShortenService
    {
        Task<UrlModel> CreateShortUrl(string url);
        Task<UrlModel?> GetByShortcode(string shortcode);
        Task<UrlModel?> GetById(int id);
        Task IncrementClickCount(int id);
        Task<bool> DeleteUrl(int Id);
    }
}
