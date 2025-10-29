using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace JACInventorySystem.Infrastructure.Data
{
    public class JACContextFactory : IDesignTimeDbContextFactory<JACContext>
    {
        public JACContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<JACContext>();

            // 👇 use the same connection string name as Program.cs
            optionsBuilder.UseSqlServer("Server=DESKTOP-RKARAP0\\SQLEXPRESS;Database=JISdb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;");

            return new JACContext(optionsBuilder.Options);
        }
    }
}
