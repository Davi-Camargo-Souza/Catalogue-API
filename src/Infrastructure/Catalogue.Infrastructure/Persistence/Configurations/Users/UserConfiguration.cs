using Catalogue.Domain.Entities.Users;
using Catalogue.Domain.ValueObjects.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Catalogue.Infrastructure.Persistence.Configurations.Users;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).ValueGeneratedNever();

        builder.Property(u => u.Username)
            .HasConversion(
                username => username.Value,
                value => new Username(value)
            )
            .IsRequired()
            .HasMaxLength(20)
            .HasColumnName("username");

        builder.Property(u => u.Email)
            .HasConversion(
                email => email.Value,
                value => new Email(value))
            .IsRequired()
            .HasMaxLength(254)
            .HasColumnName("email");
        
        builder.Property(u => u.PasswordHash)
            .HasConversion(
                password => password.Value,
                value => PasswordHash.FromHash(value)
            )
            .IsRequired()
            .HasColumnName("password_hash");

        builder.Property(u => u.CreatedAt)
            .IsRequired()
            .HasColumnName("created_at");
    }
}