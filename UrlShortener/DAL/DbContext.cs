using Microsoft.EntityFrameworkCore;
using Training.Models;

namespace Training.DAL
{
    public class ShortenDb : DbContext
    {
        public ShortenDb(DbContextOptions<ShortenDb> options)
            : base(options) { }

        public DbSet<UrlModel> Urls => Set<UrlModel>();
    }
}
