using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }


}