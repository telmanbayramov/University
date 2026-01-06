using Microsoft.EntityFrameworkCore;
using University.Entities;

namespace University.DAL.Configurations
{
    public class GroupConfigurations : IEntityTypeConfiguration<Group>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Group> builder)
        {
            builder.Property(g => g.Name)
                   .IsRequired()
                   .HasMaxLength(100);
            builder.Property(g => g.Description)
                   .HasMaxLength(200);
        }
    }
}
