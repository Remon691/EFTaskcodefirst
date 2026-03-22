using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using P01_StudentSystem.P01__StudentSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace P01_StudentSystem.P01__StudentSystem.Data.EntityTypeConfiguration
{
    internal class HomeworkSubmissionsEntityTypeConfiguration : IEntityTypeConfiguration<HomeworkSubmissions>
    {
        public void Configure(EntityTypeBuilder<HomeworkSubmissions> builder)
        {
            
            builder.HasKey(e => e.HomeworkId);

            
            builder.Property(e => e.Content)
                  .IsRequired()
                  .IsUnicode(false);

            
            builder.Property(e => e.ContentType)
                  .IsRequired();

          
        }
    }
}
