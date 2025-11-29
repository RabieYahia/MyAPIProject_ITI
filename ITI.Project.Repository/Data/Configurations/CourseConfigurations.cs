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
    public class CourseConfigurations: IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name)
            .IsRequired()       
            .HasMaxLength(100);

            builder.Property(c => c.Topic)
            .IsRequired()
            .HasMaxLength(100);

            builder.Property(c => c.Degree)
            .IsRequired()
            .HasColumnType("decimal(5, 2)");

            builder.Property(c => c.MinDegree)
            .IsRequired()
            .HasColumnType("decimal(5, 2)");

            //builder.ToTable(tb => tb.HasCheckConstraint(
            //"CK_Course_DegreeGreaterThanMinDegree", "[Degree] > [MinDegree]"));
        }
    }
}
