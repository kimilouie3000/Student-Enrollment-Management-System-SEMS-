using SEMS.Domain.Enums;

namespace SEMS.Domain.Entities;

public sealed class Student
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string UserId { get; set; } = string.Empty;
    public string StudentNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string YearLevel { get; set; } = "1st Year";
    public EnrollmentStatus EnrollmentStatus { get; set; } = EnrollmentStatus.Registered;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public ICollection<StudentDocument> Documents { get; set; } = new List<StudentDocument>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<EnrollmentRecord> Enrollments { get; set; } = new List<EnrollmentRecord>();
}

public sealed class StudentDocument
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = default!;
    public string DocumentType { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public DocumentStatus Status { get; set; } = DocumentStatus.PendingReview;
    public DateTime UploadedAtUtc { get; set; } = DateTime.UtcNow;
    public string? ReviewNotes { get; set; }
}

public sealed class Payment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = default!;
    public decimal AmountPaid { get; set; }
    public DateTime TransactionDate { get; set; }
    public string ProofFilePath { get; set; } = string.Empty;
    public PaymentStatus Status { get; set; } = PaymentStatus.PendingVerification;
    public bool IsApproved => Status == PaymentStatus.Approved;
    public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? VerifiedAtUtc { get; set; }
    public string? VerifiedByUserId { get; set; }
    public string? Remarks { get; set; }
}

public sealed class Subject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string CourseCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int CreditUnits { get; set; }
    public int MaximumCapacity { get; set; }
    public string Schedule { get; set; } = string.Empty;
    public Semester Semester { get; set; } = Semester.First;
    public string AcademicYear { get; set; } = "2026-2027";
    public ICollection<EnrollmentSubject> EnrollmentSubjects { get; set; } = new List<EnrollmentSubject>();
    public int AvailableSlots => Math.Max(0, MaximumCapacity - EnrollmentSubjects.Count);
}

public sealed class EnrollmentRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = default!;
    public Semester Semester { get; set; }
    public string AcademicYear { get; set; } = string.Empty;
    public DateTime EnrollmentDateUtc { get; set; } = DateTime.UtcNow;
    public int TotalUnits { get; set; }
    public string SlipNumber { get; set; } = string.Empty;
    public ICollection<EnrollmentSubject> Subjects { get; set; } = new List<EnrollmentSubject>();
}

public sealed class EnrollmentSubject
{
    public Guid EnrollmentRecordId { get; set; }
    public EnrollmentRecord EnrollmentRecord { get; set; } = default!;
    public Guid SubjectId { get; set; }
    public Subject Subject { get; set; } = default!;
}

public sealed class Announcement
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime PostedAtUtc { get; set; } = DateTime.UtcNow;
    public bool IsPublished { get; set; } = true;
}

public sealed class Notification
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = default!;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; } = NotificationType.Info;
    public bool IsRead { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
