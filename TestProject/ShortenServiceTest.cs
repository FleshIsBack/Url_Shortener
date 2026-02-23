using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Runtime.CompilerServices;
using Training.DAL;
using Training.Models;
using Training.Services;

namespace TestProject

     
{
    [TestClass]
    public sealed class ShortenServiceTest
    {
        private ShortenDb _db = null!;
        private ShortenService _service = null!;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<ShortenDb>()
                .UseInMemoryDatabase("ShortenDb")
                .Options;

            _db = new ShortenDb(options);
            _service = new ShortenService(_db);
        }
        [TestMethod]
        public async Task GetByShortcode_ShouldReturnUrl_WhenExists()
        {
            // Arrange
            var url = "https://www.example.com";
            var createdUrl = await _service.CreateShortUrl(url);
            var shortcode = createdUrl.ShortCode;
            // Act
            var result = await _service.GetByShortcode(shortcode);
            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(url, result.OriginaUrl);
        }
        public async Task GetByShortcode_ShouldReturnNull_WhenNotExists()
        {
            // Arrange
            var NonExistingShortcode = "NonExistingShortcode";
            // Act
            var result = await _service.GetByShortcode(NonExistingShortcode);
            // Assert
            Assert.IsNull(result);
        }



        [TestMethod]
        public async Task getShortUrl()
        {
            // Arrange
            var url = "https://www.example.com";

            // Act
            var createUrl = await _service.CreateShortUrl(url);
            var shortCode = await _service.GetById(createUrl.Id);

            // Assert
            Assert.IsNotNull(shortCode);
            Assert.AreEqual(createUrl.ShortCode, shortCode.ShortCode);
        }
        [TestMethod]
        public async Task IncrementClickCount_ShouldIncreaseCount()
        {
            // Arrange
            var Url = "https://www.example.com";
            var CreateUrl = await _service.CreateShortUrl(Url);
            var initialClickCount = CreateUrl.ClickCount;
            // Act
            await _service.IncrementClickCount(CreateUrl.Id);
            var updatedUrl = await _service.GetById(CreateUrl.Id);
            // Assert
            Assert.IsNotNull(updatedUrl);
            Assert.AreEqual(initialClickCount + 1, updatedUrl.ClickCount);
        }

        [TestMethod]
        public async Task getUrlClickCount()
        {
            // Arrange
            var Url = "https://www.example.com";

            // Act
            var CreateUrl = await _service.CreateShortUrl(Url);
            var clickcount = 5;

            for (int i = 0; i < clickcount; i++)
            {
                await _service.IncrementClickCount(CreateUrl.Id);
            }
            var clickedAmount = await _service.GetById(CreateUrl.Id);

            // Assert
            Assert.IsNotNull(clickedAmount);
            Assert.AreEqual(clickcount, clickedAmount.ClickCount);
        }

        [TestMethod]
        public async Task DeleteUrl_ShouldRemoveUrl_WhenUrlExists()
        {
            // Arrange
            var url = "https://www.example.com";
            var createdUrl = await _service.CreateShortUrl(url);

            var createdId = createdUrl.Id;

            // Act
            var result = await _service.DeleteUrl(createdId);

            // Assert
            Assert.IsTrue(result);

            var deletedUrl = await _service.GetById(createdId);
            Assert.IsNull(deletedUrl);
        }

        [TestMethod]
        public async Task DeleteUrl_ShouldReturnFalse_WhenUrlDosntExist()
        {
            // Arrange
            var NonExistingId = 999;
            // Act
            var result = await _service.DeleteUrl(NonExistingId);

            // Assert
            Assert.IsFalse(result);
        }
        [TestMethod]
        public async Task CreateShortUrl_ShouldReturnExisting_WhenDuplicateUrl()
        {
            // Arrange
            var Url = "https://www.example2.com";
            var firstCreate = await _service.CreateShortUrl(Url);

            // Act
            var SecondCreate = await _service.CreateShortUrl(Url);

            // Assert
            Assert.AreEqual(firstCreate.Id, SecondCreate.Id);
        }
        [TestMethod]
        public async Task CreateShortUrl_ShouldReturnUrl_WhenValidUrl()
        {
            // Arrange
            var Url = "https://www.example.com";
            // Act
            var CreateUrl = await _service.CreateShortUrl(Url);
            // Assert
            Assert.IsNotNull(CreateUrl);
            Assert.AreEqual(Url, CreateUrl.OriginaUrl);
        }
    }
}

