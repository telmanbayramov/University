using Microsoft.EntityFrameworkCore;
using University.Entities;

namespace University.DAL.Configurations
{
    public class StudentConfigurations : IEntityTypeConfiguration<Student>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Student> builder)
        {
            builder.Property(s => s.Name)
                   .IsRequired()
                   .HasMaxLength(100);
            builder.Property(s => s.Age)
                   .IsRequired();
            builder.Property(s => s.Email)
                   .IsRequired()
                   .HasMaxLength(150);
        }
    }
}
