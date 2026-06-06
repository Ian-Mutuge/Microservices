using Microsoft.EntityFrameworkCore;
using PlatformService.Models;

namespace PlatformService.Data
{
    public class DBContext: DbContext
    {
        public DBContext(DbContextOptions<DBContext> opt) : base(opt){ 

        }

        public DbSet<Platform> Platforms { get; set; }
    }
}
