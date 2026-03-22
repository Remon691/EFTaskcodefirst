using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using P01_StudentSystem.P01__StudentSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace P01_StudentSystem.P01__StudentSystem.Data.EntityTypeConfiguration
{
    internal class StudentsEntityTypeConfiguration : IEntityTypeConfiguration<Students>
    {
        public void Configure(EntityTypeBuilder<Students> builder)
        {
            builder.HasKey(e => e.StudentId);
            builder.Property(e => e.Name)
                    .HasMaxLength(100)
                    .IsUnicode(true);
            builder.Property(e => e.PhoneNumber)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsRequired(false);
            builder.Property(e => e.Birthday)
               .IsRequired(false);

            




        }

        private void IsRequired(bool v)
        {
            throw new NotImplementedException();
        }
    }
}
