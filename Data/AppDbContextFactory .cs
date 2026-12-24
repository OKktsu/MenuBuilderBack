// arquivo: Data/AppDbContextFactory.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MenuBuilderBack.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            
            // Usada só pelo `dotnet ef`. A connection string vem do ambiente, nunca do código.
            var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__SupabaseConnection")
                ?? Environment.GetEnvironmentVariable("SUPABASE_CONNECTION")
                ?? throw new InvalidOperationException("Defina ConnectionStrings__SupabaseConnection para rodar as migrations.");
            optionsBuilder.UseNpgsql(connectionString);

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}