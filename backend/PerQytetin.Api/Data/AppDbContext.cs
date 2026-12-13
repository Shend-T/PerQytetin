using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Data.Engagement;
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
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<ReportPhoto> ReportPhotos => Set<ReportPhoto>();

    // Abonimet & Agregimi (Engagement)
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ApplicationUser>(b =>
        {
            b.HasOne(u => u.Department)
                .WithMany()
                .HasForeignKey(u => u.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);
        });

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
                .WithMany(u => u.Assignments)
                .HasForeignKey(x => x.AssignedToUserId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(x => x.AssignedToUserId);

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

        modelBuilder.Entity<Subscription>(b =>
        {
            b.ToTable("subscriptions");
            b.HasKey(x => x.Id);

            b.HasOne(x => x.User)
                .WithMany(u => u.Subscriptions)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(x => x.Report)
                .WithMany()
                .HasForeignKey(x => x.ReportId)
                .OnDelete(DeleteBehavior.Cascade);

            // nje abonim per (user, report)
            b.HasIndex(x => new { x.UserId, x.ReportId }).IsUnique();
            b.HasIndex(x => x.ReportId);
        });

        modelBuilder.Entity<Notification>(b =>
        {
            b.ToTable("notifications");
            b.HasKey(x => x.Id);
            b.Property(x => x.Type).HasConversion<string>().HasMaxLength(30);
            b.Property(x => x.Message).IsRequired().HasMaxLength(500);

            b.HasOne(x => x.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(x => x.Report)
                .WithMany()
                .HasForeignKey(x => x.ReportId)
                .OnDelete(DeleteBehavior.Cascade);

            // lista e njoftimeve dhe numri i te palexuarave
            b.HasIndex(x => new
            {
                x.UserId,
                x.IsRead,
                x.CreatedAt,
            });
        });

        modelBuilder.Entity<Report>(r =>
        {
            r.ToTable("reports");
            r.HasKey(x => x.Id);
            r.Property(x => x.ReferenceCode).IsRequired().HasMaxLength(50);
            r.Property(x => x.Title).IsRequired().HasMaxLength(200);
            r.Property(x => x.Description).IsRequired().HasMaxLength(4000);

            r.HasOne(x => x.Citizen)
                .WithMany(u => u.Reports)
                .HasForeignKey(x => x.CitizenId)
                .OnDelete(DeleteBehavior.Restrict);
            r.HasOne(x => x.Category)
                .WithMany(c => c.Reports)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
            r.HasOne(x => x.Photo)
                .WithOne(p => p.Report)
                .HasForeignKey<ReportPhoto>(p => p.ReportId)
                .OnDelete(DeleteBehavior.Cascade);

            r.HasIndex(x => x.ReferenceCode).IsUnique();
            r.HasIndex(x => new { x.CategoryId, x.Status });
            r.HasIndex(x => x.CreatedAt);
        });

        modelBuilder.Entity<Category>(c =>
        {
            c.ToTable("categories");
            c.HasKey(x => x.Id);
            c.Property(x => x.Name).IsRequired().HasMaxLength(100);
            c.Property(x => x.Description).IsRequired().HasMaxLength(500);
            c.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<ReportPhoto>(p =>
        {
            p.ToTable("report_photos");
            p.HasKey(x => x.Id);
            p.Property(x => x.FileUrl).IsRequired().HasMaxLength(500);
            p.Property(x => x.ContentType).IsRequired().HasMaxLength(100);
            p.HasIndex(x => x.ReportId).IsUnique();
        });
    }
}
