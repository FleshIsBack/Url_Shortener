namespace UrlShortener.Models
{
    public class CreateUrlRequest
    {
        public string Url { get; set; } = string.Empty;
    }
    public class UrlResponse
    {
        public int Id { get; set; }
        public string OriginaUrl { get; set; } = string.Empty;
        public string ShortCode { get; set; } = string.Empty;
        public string ShortUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int ClickCount { get; set; }
    }
    public class UrlStatsResponse
    {
        public int Id { get; set; }
        public string ShortCode { get; set; } = string.Empty;
        public int ClickCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}
