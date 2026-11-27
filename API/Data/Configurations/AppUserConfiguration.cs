using API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.Data.Configurations;

internal class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        builder
            .HasKey(user => user.Id);
        
        builder
            .Property(user => user.Id)
            .HasDefaultValueSql("NEWID()");

        builder
            .Property(user => user.DisplayName)
            .IsRequired()
            .HasMaxLength(100);

        builder
            .Property(user => user.Email)
            .IsRequired()
            .HasMaxLength(100);
        
        builder
            .HasIndex(user => user.Email)
            .IsUnique();
    }
}
