//using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Training.DAL;
using Training.Models;
using UrlShortener.Services.Interface;

namespace Training.Services
{
    public class ShortenService : IShortenService
    {
        private static readonly Random random = new Random();

        private readonly ShortenDb _db;

        public ShortenService(ShortenDb shortenDb)
        {
            _db = shortenDb;
        }

        public async Task<UrlModel?> GetById(int id)
        {
            return await _db.Urls.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<UrlModel?> GetByShortcode(string shortcode)
        {
            return await _db.Urls.FirstOrDefaultAsync(u => u.ShortCode == shortcode);
        }

        public async Task<UrlModel> CreateShortUrl(string url)
        {
            if (Uri.TryCreate(url, UriKind.Absolute, out var uriResult) == false)
            {
                throw new ArgumentException("Invalid URL format");
            }

            var existingUrl = await _db.Urls.FirstOrDefaultAsync(u => u.OriginaUrl == url);
            if (existingUrl != null)
            {
                return existingUrl;
            }

            var shortcode = GenerateShortCode();
            var newUrl = new UrlModel
            {
                OriginaUrl = url,
                ShortCode = shortcode,
                CreatedAt = DateTime.UtcNow,
                ClickCount = 0,
            };

            _db.Urls.Add(newUrl);
            await _db.SaveChangesAsync();
            return newUrl;
        }

        public async Task<bool> DeleteUrl(int Id)
        {
            var url = await _db.Urls.FirstOrDefaultAsync(u => u.Id == Id);
            if (url != null)
            {
                _db.Urls.Remove(url);
                await _db.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }
        }


        public async Task IncrementClickCount(int id)
        {
            var url = await _db.Urls.FirstOrDefaultAsync(u => u.Id == id);

            if (url == null)
                throw new Exception("Short url Id not found");

            url.ClickCount++;

            await _db.SaveChangesAsync();
        }


        private string GenerateShortCode()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var code = new string(Enumerable.Repeat(chars, 6)
                .Select(s => s[random.Next(s.Length)]).ToArray());

            if (_db.Urls.Any(u => u.ShortCode == code))
                return GenerateShortCode();

            return code;
        }

    }
}
