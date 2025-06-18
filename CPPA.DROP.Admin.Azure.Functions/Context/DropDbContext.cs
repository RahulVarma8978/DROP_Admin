using CPPA.DROP.Admin.Azure.Functions.Models;
using Microsoft.EntityFrameworkCore;


namespace CPPA.DROP.Admin.Azure.Functions.Context
{
    public class DropDbContext : DbContext
    {
        public DropDbContext(DbContextOptions<DropDbContext> options) : base(options) { }

        public DbSet<FinancialYear> FinancialYear { get; set; }
        public DbSet<DataBroker> DataBrokers { get; set; }
        public DbSet<CommunicationTemplate> CommunicationTemplates { get; set; }
    }
}
