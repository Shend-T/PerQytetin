using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Data.Operations;
using PerQytetin.Api.Data.Reporting;
using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    // Shqyrtimi & Zgjidhja (Operations)
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Assignment> Assignments => Set<Assignment>();
    public DbSet<StatusChange> StatusChanges => Set<StatusChange>();
    public DbSet<WorkNote> WorkNotes => Set<WorkNote>();

    // Raportimi & Publikimi (Reporting)
    public DbSet<Report> Reports => Set<Report>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Department>(b =>
        {
            b.ToTable("departments");
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).IsRequired().HasMaxLength(150);
            b.Property(x => x.Municipality).IsRequired().HasMaxLength(100);
            b.Property(x => x.ContactEmail).IsRequired().HasMaxLength(200);
            b.HasIndex(x => new { x.Municipality, x.Name }).IsUnique();
        });

        modelBuilder.Entity<Assignment>(b =>
        {
            b.ToTable("assignments");
            b.HasKey(x => x.Id);

            b.HasOne(x => x.Report)
                .WithMany()
                .HasForeignKey(x => x.ReportId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(x => x.Department)
                .WithMany(d => d.Assignments)
                .HasForeignKey(x => x.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.AssignedToUser)
                .WithMany()
                .HasForeignKey(x => x.AssignedToUserId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(x => x.ReportId).HasFilter("\"IsActive\" = true").IsUnique();
        });

        modelBuilder.Entity<StatusChange>(b =>
        {
            b.ToTable("status_changes");
            b.HasKey(x => x.Id);
            b.Property(x => x.FromStatus).HasConversion<string>().HasMaxLength(20);
            b.Property(x => x.ToStatus).HasConversion<string>().HasMaxLength(20);
            b.Property(x => x.Note).HasMaxLength(1000);

            b.HasOne(x => x.Report)
                .WithMany()
                .HasForeignKey(x => x.ReportId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(x => x.ChangedByUser)
                .WithMany()
                .HasForeignKey(x => x.ChangedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(x => new { x.ReportId, x.ChangedAt });
        });

        modelBuilder.Entity<WorkNote>(b =>
        {
            b.ToTable("work_notes");
            b.HasKey(x => x.Id);
            b.Property(x => x.Body).IsRequired().HasMaxLength(2000);

            b.HasOne(x => x.Report)
                .WithMany()
                .HasForeignKey(x => x.ReportId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(x => x.Author)
                .WithMany()
                .HasForeignKey(x => x.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(x => x.ReportId);
        });

        modelBuilder.Entity<Report>(r =>
        {
            r.ToTable("reports");
            r.HasKey(x => x.Id);
        });
    }
}
