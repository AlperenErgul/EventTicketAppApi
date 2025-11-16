using EventTicketAppApi.Domain.Entities;
using EventTicketAppApi.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventTicketAppApi.Infrastructure.Persistence.Configurations;

public class EmailQueueConfiguration : IEntityTypeConfiguration<EmailQueue>
{
    public void Configure(EntityTypeBuilder<EmailQueue> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.ToEmail)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(e => e.Subject)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(e => e.Body)
            .IsRequired();

        builder.Property(e => e.Status)
            .HasConversion(
                v => v.ToString(),
                v => (EmailStatus)Enum.Parse(typeof(EmailStatus), v)
            )
            .IsRequired();

        builder.Property(e => e.SentAt);

        builder.Property(e => e.ErrorMessage)
            .HasMaxLength(500);

        builder.HasOne(e => e.Ticket)
            .WithOne(t => t.EmailQueue)
            .HasForeignKey<EmailQueue>(e => e.TicketId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}