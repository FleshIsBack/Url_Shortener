using Microsoft.AspNetCore.Mvc;
using Moq;
using Training.Models;
using UrlShortener.Controllers;
using UrlShortener.Services.Interface;

[TestClass]
public class RedirectControllerTests
{
    private Mock<IShortenService> _mockService = null!;
    private RedirectController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockService = new Mock<IShortenService>();
        _controller = new RedirectController(_mockService.Object);
    }

    [TestMethod]
    public async Task RedirectToOriginalUrl_ReturnsRedirect_WhenShortCodeExists()
    {
        // Arrange
        var urlModel = new UrlModel
        {
            Id = 1,
            OriginaUrl = "https://www.google.com",
            ShortCode = "ABC123",
            ClickCount = 0
        };

        _mockService.Setup(s => s.GetByShortcode("ABC123")).ReturnsAsync(urlModel);
        _mockService.Setup(s => s.IncrementClickCount(1)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.RedirectToOriginalUrl("ABC123") as RedirectResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("https://www.google.com", result.Url);
    }

    [TestMethod]
    public async Task RedirectToOriginalUrl_IncrementsClickCount()
    {
        // Arrange
        var urlModel = new UrlModel
        {
            Id = 5,
            OriginaUrl = "https://www.example.com",
            ShortCode = "XYZ789",
            ClickCount = 10
        };

        _mockService.Setup(s => s.GetByShortcode("XYZ789")).ReturnsAsync(urlModel);
        _mockService.Setup(s => s.IncrementClickCount(5)).Returns(Task.CompletedTask);

        // Act
        await _controller.RedirectToOriginalUrl("XYZ789");

        // Assert
        _mockService.Verify(s => s.IncrementClickCount(5), Times.Once);
    }

    [TestMethod]
    public async Task RedirectToOriginalUrl_ReturnsNotFound_WhenShortCodeNotExists()
    {
        // Arrange
        _mockService.Setup(s => s.GetByShortcode("INVALID")).ReturnsAsync((UrlModel?)null);

        // Act
        var result = await _controller.RedirectToOriginalUrl("INVALID") as NotFoundResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(404, result.StatusCode);
    }

    [TestMethod]
    public async Task RedirectToOriginalUrl_DoesNotIncrementClick_WhenNotFound()
    {
        // Arrange
        _mockService.Setup(s => s.GetByShortcode("INVALID")).ReturnsAsync((UrlModel?)null);

        // Act
        await _controller.RedirectToOriginalUrl("INVALID");

        // Assert
        _mockService.Verify(s => s.IncrementClickCount(It.IsAny<int>()), Times.Never);
    }

    [TestMethod]
    public async Task RedirectToOriginalUrl_ReturnsNotFound_WhenExceptionThrown()
    {
        // Arrange
        _mockService.Setup(s => s.GetByShortcode("ERROR")).ThrowsAsync(new EntryPointNotFoundException());

        // Act
        var result = await _controller.RedirectToOriginalUrl("ERROR") as NotFoundResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(404, result.StatusCode);
    }
}