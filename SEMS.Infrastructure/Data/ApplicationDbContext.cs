using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SEMS.Domain.Entities;
using SEMS.Infrastructure.Identity;

namespace SEMS.Infrastructure.Data;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<StudentDocument> StudentDocuments => Set<StudentDocument>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<EnrollmentRecord> EnrollmentRecords => Set<EnrollmentRecord>();
    public DbSet<EnrollmentSubject> EnrollmentSubjects => Set<EnrollmentSubject>();
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Student>().HasIndex(x => x.StudentNumber).IsUnique();
        builder.Entity<Student>().HasIndex(x => x.Email).IsUnique();
        builder.Entity<Subject>().HasIndex(x => x.CourseCode).IsUnique();
        builder.Entity<EnrollmentSubject>().HasKey(x => new { x.EnrollmentRecordId, x.SubjectId });
        builder.Entity<Payment>().Property(x => x.AmountPaid).HasPrecision(18, 2);
        builder.Entity<Announcement>().HasData(
            new Announcement { Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), Title = "Admissions Are Open", Body = "Enroll now and secure your future with IDSC." },
            new Announcement { Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), Title = "Payment Advisory", Body = "Upload proof of payment in the student portal for registrar verification." });
        builder.Entity<Subject>().HasData(
            new Subject { Id = Guid.Parse("10000000-0000-0000-0000-000000000001"), CourseCode = "IT101", Title = "Introduction to Computing", CreditUnits = 3, MaximumCapacity = 40, Schedule = "MWF 8:00-9:00 AM" },
            new Subject { Id = Guid.Parse("10000000-0000-0000-0000-000000000002"), CourseCode = "GE101", Title = "Understanding the Self", CreditUnits = 3, MaximumCapacity = 45, Schedule = "TTh 10:00-11:30 AM" },
            new Subject { Id = Guid.Parse("10000000-0000-0000-0000-000000000003"), CourseCode = "MATH101", Title = "College Algebra", CreditUnits = 3, MaximumCapacity = 35, Schedule = "MWF 1:00-2:00 PM" });
    }
}
