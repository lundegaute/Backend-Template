using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Backend.Models;


public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> entity)
    {
        entity.HasKey(u => u.Id);

        // Email should be unique
        entity.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(100);
        entity.HasIndex(u => u.Email)
            .IsUnique();
        entity.HasOne(u => u.Role)
            .WithMany()
            .HasForeignKey("RoleId")
            .IsRequired();

        entity.Property(u => u.HashedPassword)
            .IsRequired();

        entity.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(50);
        entity.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(50);


    }
}