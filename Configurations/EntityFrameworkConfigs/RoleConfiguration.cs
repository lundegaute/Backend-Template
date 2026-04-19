using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Backend.Models;


public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure (EntityTypeBuilder<Role> entity )
    {
        entity.HasKey(r => r.Id);

        entity.Property(r => r.Name)
            .IsRequired();
        entity.HasIndex(r => r.Name)
            .IsUnique();
            
        entity.Property(r => r.Description)
            .HasMaxLength(100)
            .IsRequired();
    }
}