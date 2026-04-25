using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ConsoleApp1.eventHubModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsoleApp1.eventHubConfigurations
{
    public class RegistrationConfiguration : IEntityTypeConfiguration<Registration>
    {
        public void Configure(EntityTypeBuilder<Registration> builder)
        {
            builder.ToTable("Registrations");

            builder.HasKey(r=> new {r.AttendeeId, r.EventId});
            builder.HasOne(r=> r.Attendee)
            .WithMany(a=> a.Registrations)
            .HasForeignKey(r=> r.AttendeeId);
            builder.Property<DateTime>("AddedAt")
                    .HasDefaultValueSql("GETDATE()")
                    .ValueGeneratedOnAdd();

            builder.Property<DateTime>("LastModifiedAt")
            .HasDefaultValueSql("GETDATE()")
            .ValueGeneratedOnAddOrUpdate();
        }
    }
}