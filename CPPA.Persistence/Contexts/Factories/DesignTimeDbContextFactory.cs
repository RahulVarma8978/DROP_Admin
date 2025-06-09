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
            //optionsBuilder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            //optionsBuilder.UseSqlServer("Server=.;Database=CPPA;Integrated Security=true;TrustServerCertificate=True;");
            optionsBuilder.UseSqlServer("Server=tcp:ds-cdt-ods-pub-cppa-drop-w-p-001.database.windows.net,1433;Initial Catalog=DB-CDT-ODS-PUB-DROP-W-NEW-APP-ARCH-D-001;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;Authentication='Active Directory Interactive';");

            // Provide a dummy user for design-time
            var dummyUserService = new DummyCurrentUserService();

            return new CPPADbContext(optionsBuilder.Options, dummyUserService);
        }

        private class DummyCurrentUserService : ICurrentUserService
        {
            public string? UserId => "design-user";
            public string? UserName => "design-user";
            public IEnumerable<string> Roles => Enumerable.Empty<string>();
            public string? UserType => "System";
        }
    }
}
