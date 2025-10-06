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
        public DbSet<DataBrokerKey> DataBrokerKey { get; set; }
        public DbSet<DataDownload> DataDownload { get; set; }
        public DbSet<CppaUser> CppaUsers { get; set; }
        public DbSet<LookUpCode> LookUpCode { get; set; }
        public DbSet<Status> status { get; set; }
        public DbSet<DataExport> DataExport { get; set; }
        public DbSet<DataUpload> DataUpload { get; set; }
    }
}
