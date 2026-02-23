using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Moq;
using Training.Models;
using UrlShortener.Models;
using UrlShortener.Services.Interface;
using Microsoft.AspNetCore.Http.HttpResults;

[TestClass]
public class ShortenControllerTests
{
    private Mock<IShortenService> _mockService = null!;
    private Shorten _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockService = new Mock<IShortenService>();
        _controller = new Shorten(_mockService.Object);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Scheme = "https";
        httpContext.Request.Host = new HostString("localhost:5155");
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };
    }

    [TestMethod]
    public async Task GetById_ReturnsUrl_WhenExists()
    {
        // Arrange
        var expectedUrl = new UrlModel
        {
            Id = 1,
            OriginaUrl = "https://www.example.com",
            ShortCode = "ABC123"
        };
        _mockService.Setup(s => s.GetById(1)).ReturnsAsync(expectedUrl);

        // Act
        var actionResult = await _controller.GetById(1);
        var result = actionResult.Result as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);
        var returnedUrl = result.Value as UrlModel;
        Assert.AreEqual(expectedUrl.Id, returnedUrl?.Id);
    }

    [TestMethod]
    public async Task GetById_ReturnsNotFound_WhenNotExists()
    {
        // Arrange
        _mockService.Setup(s => s.GetById(999)).ReturnsAsync((UrlModel?)null);

        // Act
        var actionResult = await _controller.GetById(999);
        var result = actionResult.Result as NotFoundObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(404, result.StatusCode);
    }

    [TestMethod]
    public async Task GetByShortCode_ReturnsUrl_WhenExists()
    {
        // Arrange
        var expectedUrl = new UrlModel
        {
            Id = 1,
            OriginaUrl = "https://www.example.com",
            ShortCode = "ABC123"
        };
        _mockService.Setup(s => s.GetByShortcode("ABC123")).ReturnsAsync(expectedUrl);

        // Act
        var actionResult = await _controller.GetByShortCode("ABC123");
        var result = actionResult.Result as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        var returnedUrl = result.Value as UrlModel;
        Assert.AreEqual("ABC123", returnedUrl?.ShortCode);
    }

    [TestMethod]
    public async Task CreateShortUrl_ReturnsUrlResponse()
    {
        // Arrange
        var request = new CreateUrlRequest { Url = "https://www.example.com" };
        var createdModel = new UrlModel
        {
            Id = 1,
            OriginaUrl = "https://www.example.com",
            ShortCode = "ABC123",
            ClickCount = 0
        };

        _mockService.Setup(s => s.CreateShortUrl(request.Url)).ReturnsAsync(createdModel);

        // Act
        var actionResult = await _controller.CreateShortUrl(request);
        var result = actionResult.Result as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);

        var response = result.Value as UrlResponse;
        Assert.IsNotNull(response);
        Assert.AreEqual(1, response.Id);
        Assert.AreEqual("ABC123", response.ShortCode);
        Assert.AreEqual("https://localhost:5155/ABC123", response.ShortUrl);
    }

    [TestMethod]
    public async Task DeleteUrl_ReturnsNoContent_WhenDeleted()
    {
        // Arrange
        _mockService.Setup(s => s.DeleteUrl(1)).ReturnsAsync(true);

        // Act
        var result = await _controller.DeleteUrl(1) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);
    }

    [TestMethod]
    public async Task DeleteUrl_ReturnsNotFound_WhenNotExists()
    {
        // Arrange
        _mockService.Setup(s => s.DeleteUrl(999)).ReturnsAsync(false);

        // Act
        var result = await _controller.DeleteUrl(999) as NotFoundObjectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(404, result.StatusCode);
    }
}