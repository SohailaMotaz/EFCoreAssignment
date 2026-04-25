using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ConsoleApp1.eventHubModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsoleApp1.eventHubConfigurations
{
    public class BadgeConfiguration: IEntityTypeConfiguration<Badge>
    {
        public void Configure(EntityTypeBuilder<Badge> builder)
        {
            builder.ToTable("Badges");

            builder.Property(b => b.Id)
                .HasDefaultValueSql("NEWSEQUENTIALID()");

            builder.HasOne(b=> b.Attendee)
            .WithOne(a=> a.Badge)
            .HasForeignKey<Badge>(b=> b.AttendeeId);

            builder.Property(b=> b.DateIssued)
             .HasDefaultValueSql("GETDATE()")
             .ValueGeneratedOnAdd();
            
        }
    }
}