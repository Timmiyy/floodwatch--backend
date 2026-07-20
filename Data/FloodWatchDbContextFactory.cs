using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FloodWatch_Backend.Data;

public class FloodWatchDbContextFactory : IDesignTimeDbContextFactory<FloodWatchDbContext>
{
    public FloodWatchDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<FloodWatchDbContext>();
        optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=FloodWatchDb;Trusted_Connection=True;MultipleActiveResultSets=true");

        return new FloodWatchDbContext(optionsBuilder.Options);
    }
}
