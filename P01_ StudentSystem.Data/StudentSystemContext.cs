using Microsoft.EntityFrameworkCore;
using P01_StudentSystem.P01__StudentSystem.Data.EntityTypeConfiguration;
using P01_StudentSystem.P01__StudentSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace P01_StudentSystem.P01__StudentSystem.Data
{
    internal class StudentSystemContext :DbContext
    {
        //public DbSet<Courses>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=DESKTOP-FKGFAP3\\MYSQL;Initial Catalog=Student_System,;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(StudentsEntityTypeConfiguration).Assembly);
        }
    }
}
