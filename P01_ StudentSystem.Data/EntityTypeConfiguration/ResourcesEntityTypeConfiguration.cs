using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using P01_StudentSystem.P01__StudentSystem.Models;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace P01_StudentSystem.P01__StudentSystem.Data.EntityTypeConfiguration
{
    internal class ResourcesEntityTypeConfiguration : IEntityTypeConfiguration<Resources>
    {
        public void Configure(EntityTypeBuilder<Resources> builder)
        {
            builder.HasKey(e=>e.ResourceId);
            builder.Property(e=>e.Name)
                .HasMaxLength(50)
                .IsUnicode(true);
            builder.Property(e => e.Url)
               .IsUnicode(false);
            builder.HasOne(e => e.Courses)
          .WithMany(c => c.Resources)
          .HasForeignKey(e => e.CourseId);

            //        Resource:
            //            o ResourceId
            //o Name(up to 50 characters, unicode)
            //o Url(not unicode)
            //o ResourceType(enum – can be Video, Presentation, Document or Other)
            //o CourseId
        }
    }
}
