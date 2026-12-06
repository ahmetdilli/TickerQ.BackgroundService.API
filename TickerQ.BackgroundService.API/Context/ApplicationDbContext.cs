using Microsoft.EntityFrameworkCore;

namespace TickerQ.BackgroundService.API.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
            
        }
    }
}
