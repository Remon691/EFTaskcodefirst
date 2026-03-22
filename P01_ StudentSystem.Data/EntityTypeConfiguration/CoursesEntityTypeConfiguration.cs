using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using P01_StudentSystem.P01__StudentSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace P01_StudentSystem.P01__StudentSystem.Data.EntityTypeConfiguration
{
    internal class CoursesEntityTypeConfiguration : IEntityTypeConfiguration<Courses>
    {
        public void Configure(EntityTypeBuilder<Courses> builder)
        {
            builder.HasKey(e => e.CourseId);
            builder.Property(e => e.Name)
                .HasMaxLength(80)
                .IsUnicode(true);
            builder.Property(e => e.Description)
                .IsUnicode(true)
                .IsRequired(false);
            // Course → StudentsEnrolled
            builder.HasMany(c => c.StudentCourses)
                   .WithOne(sc => sc.Courses)
                   .HasForeignKey(sc => sc.CourseId);

            // Course → Resources
            builder.HasMany(c => c.Resources)
                   .WithOne(r => r.Courses)
                   .HasForeignKey(r => r.CourseId);

            // Course → HomeworkSubmissions
            builder.HasMany(c => c.Homeworks)
                   .WithOne(h => h.Courses)
                   .HasForeignKey(h => h.CourseId);

            //o Name(up to 80 characters, unicode)
            //o Description(unicode, not required)
        }
    }
}
