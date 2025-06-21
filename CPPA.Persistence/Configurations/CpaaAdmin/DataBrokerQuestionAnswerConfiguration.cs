using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.CpaaAdmin;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CPPA.Persistence.Configurations.CpaaAdmin
{
    public class DataBrokerQuestionAnswerConfiguration : IEntityTypeConfiguration<DataBrokerQuestionAnswer>
    {
        public void Configure(EntityTypeBuilder<DataBrokerQuestionAnswer> builder)
        {
            builder.ToTable("DataBrokerQuestionAnswers");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .IsRequired();

            builder.Property(e => e.DataBrokerId)
                .IsRequired();

            builder.Property(e => e.QuestionId)
                .IsRequired();

            builder.Property(e => e.StatusCodeId)
                .IsRequired();

            builder.Property(e => e.QuestionAnswers)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(e => e.Comments)
                .IsRequired();

            builder.Property(e => e.CreatedBy)
                .IsRequired();

            builder.Property(e => e.CreatedAt)
                .IsRequired();

            builder.Property(e => e.UpdatedBy)
                .IsRequired(false);

            builder.Property(e => e.UpdatedAt)
                .IsRequired(false);

            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            //builder.HasOne(e => e.DataBroker)
            //    .WithMany()
            //    .HasForeignKey(e => e.DataBrokerId)
            //    .OnDelete(DeleteBehavior.Cascade);

            //builder.HasOne(e => e.Question)
            //    .WithMany(q => q.DataBrokerQuestionAnswers)
            //    .HasForeignKey(e => e.QuestionId)
            //    .OnDelete(DeleteBehavior.Cascade);

            //builder.HasOne(e => e.StatusCode)
            //    .WithMany()
            //    .HasForeignKey(e => e.StatusCodeId)
            //    .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
