using Microsoft.VisualStudio.TestTools.UnitTesting;
using Training.Services;

namespace Test
{
    [TestClass]
    public class ShortenServiceTests
    {
        [TestMethod]
        public void GetShortUrl_ReturnsShortUrl()
        {
            var service = new ShortenService(); // Ensure ShortenService is defined in the UrlShortener.Services namespace  
        }
    }
}
