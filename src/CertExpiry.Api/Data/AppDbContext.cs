using Microsoft.EntityFrameworkCore;

namespace CertExpiry.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<User> Users => Set<User>();
    public DbSet<CertificationType> CertificationTypes => Set<CertificationType>();
    public DbSet<Certification> Certifications => Set<Certification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(user =>
        {
            user.Property(u => u.Role).HasConversion<string>();

            user.HasOne(u => u.Organization)
                .WithMany(o => o.Users)
                .HasForeignKey(u => u.OrganizationId);

            user.HasOne(u => u.Manager)
                .WithMany(u => u.DirectReports)
                .HasForeignKey(u => u.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CertificationType>()
            .HasOne(t => t.Organization)
            .WithMany(o => o.CertificationTypes)
            .HasForeignKey(t => t.OrganizationId);

        modelBuilder.Entity<Certification>(cert =>
        {
            cert.HasOne(c => c.User)
                .WithMany(u => u.Certifications)
                .HasForeignKey(c => c.UserId);

            cert.HasOne(c => c.CertificationType)
                .WithMany(t => t.Certifications)
                .HasForeignKey(c => c.CertificationTypeId);
        });
    }
}
