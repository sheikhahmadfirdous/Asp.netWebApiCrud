using Microsoft.EntityFrameworkCore;
using StudentCRUDApi.Models;

namespace StudentCRUDApi.Data
{

        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options)
                : base(options)
            {
            }

            public DbSet<Student> Students { get; set; }
        }
}



