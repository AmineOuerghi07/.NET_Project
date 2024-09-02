using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {

            builder.HasKey(u => u.Id);

            // Configure Email as an owned type
            builder.OwnsOne(u => u.Email, owned =>
            {
                owned.Property(e => e.Value).HasColumnName("Email").IsRequired();
            });

            // Configure Username as an owned type
            builder.OwnsOne(u => u.Username, owned =>
            {
                owned.Property(e => e.Value).HasColumnName("Username").IsRequired();
            });

            // Configure RefreshToken as an owned type
            builder.OwnsOne(u => u.RefreshToken, owned =>
            {
                owned.Property(e => e.Value).HasColumnName("RefreshToken").IsRequired();
            });

            // Configure Password as an owned type
            builder.OwnsOne(u => u.Password, owned =>
            {
                owned.Property(e => e.Value).HasColumnName("Password").IsRequired();
            });

            // Configure RefreshTokenExpiry as an owned type
            builder.OwnsOne(u => u.RefreshTokenExpiry, owned =>
            {
                owned.Property(e => e.Value).HasColumnName("RefreshTokenExpiry").IsRequired();
            });

            // Configure Status as an owned type
            builder.OwnsOne(u => u.Status, owned =>
            {
                owned.Property(e => e.Value).HasColumnName("Status").IsRequired();
            });

            // Configure UserSecretTFA as an owned type
            builder.OwnsOne(u => u.UserSecretTFA, owned =>
            {
                owned.Property(e => e.Value).HasColumnName("UserSecretTFA").IsRequired();
            });

            // Configure MultiFactorAuthentifiacation as an owned type
            builder.OwnsOne(u => u.MultiFactorAuthentifiacation, owned =>
            {
                owned.Property(e => e.IsEnabled).HasColumnName("MultiFactorAuthentifiacation").IsRequired();
            });
        
        }
    }
}
