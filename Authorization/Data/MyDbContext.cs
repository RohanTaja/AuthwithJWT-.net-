using Authorization.Entities;
using Microsoft.EntityFrameworkCore;

namespace Authorization.Data
{
    public class MyDbContext: DbContext

    {
        public MyDbContext(DbContextOptions<MyDbContext> options):base(options)
        {
        }
        public DbSet<User> Users { get; set; }
    }
}
