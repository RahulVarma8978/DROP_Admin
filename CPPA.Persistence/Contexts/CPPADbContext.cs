using CPPA.Domain.Entities.Base;
using CPPA.Domain.Entities.Consumer;
using CPPA.Domain.Entities.Consumers;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.Persistence.Contexts.SeedData;
using CPPA.SharedKernel.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CPPA.Persistence.Contexts
{
    public class CPPADbContext : DbContext
    {

        private readonly ICurrentUserService _currentUserService;
        public CPPADbContext(DbContextOptions<CPPADbContext> options, ICurrentUserService currentUserService)
            : base(options)
        {
            _currentUserService = currentUserService;
        }

        public DbSet<Consumer> Consumers { get; set; }
        public DbSet<ConsumerName> ConsumerNames { get; set; }
        public DbSet<ConsumerNamesDeletionStatus> ConsumerNamesDeletionStatuses { get; set; }
        public DbSet<ConsumerEmail> ConsumerEmails { get; set; }
        public DbSet<ConsumerEmailDeletionStatus> ConsumerEmailDeletionStatuses { get; set; }
        public DbSet<ConsumerPhone> ConsumerPhones { get; set; }
        public DbSet<ConsumerPhonesDeletionStatus> ConsumerPhonesDeletionStatuses { get; set; }
        public DbSet<ConsumerDevice> ConsumerDevices { get; set; }
        public DbSet<ConsumerDeviceDeletionStatus> ConsumerDeviceDeletionStatuses { get; set; }
        public DbSet<ConsumerZipCode> ConsumerZipCodes { get; set; }
        public DbSet<CountryList> CountryLists { get; set; }
        public DbSet<ConsumerAgent> ConsumerAgents { get; set; }

        public DbSet<ConsumerZipCodesDeletionStatus> ConsumerZipCodesDeletionStatuses { get; set; }
        public DbSet<CommunicationTemplate> CommunicationTemplates { get; set; }
        public DbSet<DataBroker> DataBrokers { get; set; }
        public DbSet<DataBrokerKey> DataBrokerKeys { get; set; }
        public DbSet<DataBrokerQuestionAnswer> DataBrokerQuestionAnswers { get; set; }
        public DbSet<DataBrokerQuestion> DataBrokerQuestions { get; set; }
        public DbSet<DataBrokerUser> DataBrokerUsers { get; set; }
        public DbSet<DropRequest> DropRequests { get; set; }
        public DbSet<DropRequestStatus> DropRequestStatuses { get; set; }
        public DbSet<DropRequestExcludedDataBroker> DropRequestExcludedDataBrokers { get; set; }
        public DbSet<FinancialYear> FinancialYears { get; set; }
        public DbSet<LookUpCode> LookUpCodes { get; set; }
        public DbSet<LookUpType> LookUpTypes { get; set; }
        public DbSet<Notes> Notes { get; set; }
        public DbSet<DatabrokerPayment> DatabrokerPayments { get; set; }

        public DbSet<DatabrokerAdditionalInformation> DatabrokerAdditionalInformations { get; set; }

        public DbSet<CppaUser> CppaUsers { get; set; }
        public DbSet<DataDownload> DataDownloads { get; set; }
        public DbSet<Complaint> Complaints { get; set; }
        public DbSet<DataExport> DataExports { get; set; }
        public DbSet<DataUpload> DataUploads { get; set; }
        public DbSet<DataAmend> DataAmends { get; set; }
        public DbSet<Subscriptionemail> Subscriptionemails { get; set; }
        public DbSet<BrokerWorkItem> BrokerWorkItem { get; set; }
        public DbSet<ConsumerActivityLog> ConsumerActivityLog { get; set; }
        public DbSet<ConsumerNotes> ConsumerNotes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CPPADbContext).Assembly);

            // Apply seed data
            LookUpTypeSeedData.Seed(modelBuilder.Entity<LookUpType>());
            LookUpCodeSeedData.Seed(modelBuilder.Entity<LookUpCode>());
            FinancialYearSeedData.Seed(modelBuilder.Entity<FinancialYear>());
            DatabrokerSeedData.Seed(modelBuilder.Entity<DataBroker>());
            CommunicationTemplatesSeedData.Seed(modelBuilder.Entity<CommunicationTemplate>());
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker
                .Entries<EntityBase>()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            var user = _currentUserService.UserName ?? "System";

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = DateTime.Now;
                    entry.Entity.CreatedBy = user;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = DateTime.Now;
                    entry.Entity.UpdatedBy = user;
                }
                //Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(entry));
                
            }
            try
            {
                return await base.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }


        }
    }
}
