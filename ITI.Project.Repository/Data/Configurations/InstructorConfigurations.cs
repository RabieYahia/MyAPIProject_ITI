using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectITI.MVC.DAL.Models;

public class InstructorConfigurations : IEntityTypeConfiguration<Instructor>
{
    public void Configure(EntityTypeBuilder<Instructor> builder)
    {
        // Define Primary Key
        builder.HasKey(i => i.Id);

        // Configure Properties
        builder.Property(i => i.Name)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(i => i.Salary)
               .HasColumnType("decimal(18, 2)");

        builder.Property(i => i.Address)
               .HasMaxLength(250);

        builder.Property(i => i.Image)
               .IsRequired(false); // Image is optional

        // Make the Foreign Key property required
        builder.Property(i => i.DeptId).IsRequired();

        // Define the relationship with Department (Only Once)
        builder.HasOne(i => i.Department)
               .WithMany(d => d.Instructors)
               .HasForeignKey(i => i.DeptId);
    }
}