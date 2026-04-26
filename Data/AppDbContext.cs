using Microsoft.EntityFrameworkCore;
using NikiaWebApi.Models;

namespace NikiaWebApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<StudentInfo> StudentInfos { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
    }
}
