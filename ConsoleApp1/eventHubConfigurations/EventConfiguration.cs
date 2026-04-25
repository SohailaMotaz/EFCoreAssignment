using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ConsoleApp1.eventHubModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsoleApp1.eventHubConfigurations
{
  public class EventConfiguration : IEntityTypeConfiguration<Event>
  {
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.ToTable("Events");

        builder.HasOne(e => e.ParentEvent)
        .WithMany(p => p.SmallerEvents)
        .HasForeignKey(e=> e.ParentEventId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Organizer)
        .WithMany(o => o.Events)
        .HasForeignKey(e => e.OrganizerId);

        builder.Property<DateTime>("AddedAt")
        .HasDefaultValueSql("GETDATE()")
        .ValueGeneratedOnAdd();

        builder.Property<DateTime>("LastModifiedAt")
        .HasDefaultValueSql("GETDATE()")
        .ValueGeneratedOnAddOrUpdate();
    }
  }
} 