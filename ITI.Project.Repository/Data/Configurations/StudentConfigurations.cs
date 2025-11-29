using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectITI.MVC.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectITI.MVC.DAL.Configurations
{
    public class StudentConfigurations : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(s => s.SSN);

            builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(100);

            builder.Property(s => s.Email)
            .IsRequired(false)
            .HasMaxLength(150);

            builder.HasIndex(s => s.Email)
            .IsUnique();

            // Configure the optional one-to-many relationship with Department
            // This replaces the [ForeignKey("Department")] attribute
            builder.HasOne(student => student.Department)
                   .WithMany(department => department.Students)
                   .HasForeignKey(student => student.DeptId)
                   .IsRequired(false); // Makes the relationship optional (nullable foreign key)
        }
    }
}
