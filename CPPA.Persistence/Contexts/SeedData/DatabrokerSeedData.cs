using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.CpaaAdmin;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CPPA.Persistence.Contexts.SeedData
{
    public static class DatabrokerSeedData
    {
        public static void Seed(EntityTypeBuilder<DataBroker> builder)
        {
            builder.HasData(
                new DataBroker
                {
                    Id = Guid.Parse("9c2b17c1-ff9e-4f79-a43d-9823c1f4a88e"),
                    OrganizationName = "Global Tech Solutions",
                    BusinessName = "Global Tech Solutions LLC",
                    PrimaryWebSite = "https://www.globaltechsolutions.com",
                    Address = "1234 Tech Street, Silicon Valley, CA 94043",
                    PrimaryEmailAddress = "contact@test.com",
                    PrimaryPhoneNumber = "+1-800-123-4567",
                    PrimaryAddressComments = "Main office, building A",
                    PointOfContactLastName = "Smith",
                    PointOfContactFirstName = "John",
                    PointOfContactMidddleName = "M", // Corrected typo
                    PointOfContactEmailAddress = "john.smith@test.com",
                    PointOfContactPhoneNumber = "+1-800-765-4321",
                    FinancialYearId = Guid.Parse("8d3b8e3f-91d7-4c92-b764-58d307c74f17"),
                    StatusCodeId = Guid.Parse("943DF76D-D5ED-4238-BFA4-F068F0346C26"),
                    CreatedBy = "System",
                    CreatedAt = new DateTime(2025, 6, 5, 0, 0, 0, DateTimeKind.Utc)
                 },
                 new DataBroker
                 {
                     Id = Guid.Parse("9c2b17c1-ff9e-4f79-a43d-9823c1f4a99e"),
                     OrganizationName = "Tech Solutions",
                     BusinessName = "Tech Solutions LLC",
                     PrimaryWebSite = "https://www.techsolutions.com",
                     Address = "10833 Folsom Blvd, Silicon Valley, CA 94043",
                     PrimaryEmailAddress = "reachout@test.com",
                     PrimaryPhoneNumber = "+1-900-234-4567",
                     PrimaryAddressComments = "Main office, building A",
                     PointOfContactLastName = "Tony",
                     PointOfContactFirstName = "Luke",
                     PointOfContactMidddleName = "", 
                     PointOfContactEmailAddress = "tony.luke@test.com",
                     PointOfContactPhoneNumber = "+1-916-765-4321",
                     FinancialYearId = Guid.Parse("AA1D3C92-BB8E-4BC7-B8DE-F5414E2A2B35"),
                     StatusCodeId = Guid.Parse("D9BAD653-4943-4800-AC5E-A984EF8FDF6E"),
                     CreatedBy = "System",
                     CreatedAt = new DateTime(2025, 6, 5, 0, 0, 0, DateTimeKind.Utc)
                    


                 }
            );
        }
    }
}