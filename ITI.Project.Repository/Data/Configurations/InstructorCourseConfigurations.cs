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
    public class InstructorCourseConfigurations : IEntityTypeConfiguration<InstructorCourse>
    {
        public void Configure(EntityTypeBuilder<InstructorCourse> builder)
        {
            builder.HasKey(ic => new { ic.CourseId, ic.InstructorId });

            builder.HasOne(ic => ic.Course)
               .WithMany(c => c.InstructorCourses)
               .HasForeignKey(ic => ic.CourseId);

            builder.HasOne(ic => ic.Instructor)
               .WithMany(i => i.InstructorCourses)
               .HasForeignKey(ic => ic.InstructorId);

            builder.Property(ic => ic.RateHour)
               .HasColumnType("decimal(10, 2)");
        }

        }
}
