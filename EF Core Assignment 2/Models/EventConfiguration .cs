using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Assignment_2.Models
{
    public class EventConfiguration : IEntityTypeConfiguration<Event>
    {
    public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.Property(e => e.Title)
                   .IsRequired();

            builder.HasOne(e => e.ParentEvent)
                   .WithMany(e => e.Sessions)
                   .HasForeignKey(e => e.ParentEventId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property<DateTime>("CreatedAt");
            builder.Property<DateTime>("UpdatedAt");

            builder.ToTable("Events");
        }
    }
}
