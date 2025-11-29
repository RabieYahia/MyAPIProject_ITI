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
    public class DepartmentConfigurations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasKey(D => D.DeptId);

            builder.Property(D => D.DeptId).UseIdentityColumn(10, 10);
            builder.Property(D => D.Location).IsRequired(false);
            builder.Property(D => D.Name).HasMaxLength(50);
        }
       
    }
}
