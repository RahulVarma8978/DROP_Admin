using CPPA.SharedKernel.Interfaces;
using CPPA.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace CPPA.Persistence.Contexts.Factories
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<CPPADbContext>
    {
        public CPPADbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .AddUserSecrets<DesignTimeDbContextFactory>()
                // ✅ correct UserSecrets scope
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<CPPADbContext>();
            //optionsBuilder.UseSqlServer(configuration.GetConnectionString("AzureDbConnection"));
            optionsBuilder.UseSqlServer(configuration.GetConnectionString("AzureDbConnection"));

            // Provide a dummy user for design-time
            var dummyUserService = new DummyCurrentUserService();

            return new CPPADbContext(optionsBuilder.Options, dummyUserService);
        }

        private class DummyCurrentUserService : ICurrentUserService
        {
            public string? UserId { get => "design-user"; set { } }
            public string? UserName { get => "design-user"; set { } }
            public IEnumerable<string> Roles { get => Enumerable.Empty<string>(); set { } }
            public string? UserType { get => "System"; set { } }
            public string? Email { get => "design-user@gmail.com"; set { } }
        }
    }
}
