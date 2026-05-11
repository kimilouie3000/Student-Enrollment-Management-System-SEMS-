using SEMS.Application.DTOs;
using SEMS.Domain.Entities;
using SEMS.Domain.Enums;
using SEMS.Domain.Interfaces;

namespace SEMS.Application.Services;

public interface IStudentService
{
    Task<StudentDashboardDto> GetDashboardAsync(string userId, CancellationToken cancellationToken = default);
    Task UploadDocumentAsync(Guid studentId, string documentType, string fileName, string filePath, CancellationToken cancellationToken = default);
}

public sealed class StudentService(IStudentRepository students) : IStudentService
{
    public async Task<StudentDashboardDto> GetDashboardAsync(string userId, CancellationToken cancellationToken = default)
    {
        var student = await students.GetByUserIdAsync(userId, cancellationToken) ?? throw new InvalidOperationException("Student profile not found.");
        var paymentStatus = student.Payments.OrderByDescending(p => p.SubmittedAtUtc).FirstOrDefault()?.Status ?? PaymentStatus.NotSubmitted;
        var notifications = student.Enrollments.Select(e => new NotificationDto("Enrollment Confirmed", $"Slip {e.SlipNumber} is ready.", NotificationType.Success, e.EnrollmentDateUtc)).Take(5).ToList();
        return new StudentDashboardDto(student.StudentNumber, $"{student.FirstName} {student.LastName}", student.EnrollmentStatus, paymentStatus, student.Documents.Count, notifications);
    }

    public async Task UploadDocumentAsync(Guid studentId, string documentType, string fileName, string filePath, CancellationToken cancellationToken = default)
    {
        var student = await students.GetByIdAsync(studentId, cancellationToken) ?? throw new InvalidOperationException("Student not found.");
        student.Documents.Add(new StudentDocument { StudentId = studentId, DocumentType = documentType, FileName = fileName, FilePath = filePath });
        student.EnrollmentStatus = EnrollmentStatus.DocumentsUploaded;
        await students.SaveChangesAsync(cancellationToken);
    }
}

public interface IPaymentService { Task<Payment> SubmitAsync(SubmitPaymentRequest request, CancellationToken cancellationToken = default); Task ApproveAsync(Guid paymentId, string registrarUserId, CancellationToken cancellationToken = default); Task RejectAsync(Guid paymentId, string remarks, CancellationToken cancellationToken = default); }

public interface IEnrollmentService
{
    Task<List<SubjectDto>> GetAvailableSubjectsAsync(Semester? semester, string? academicYear, string? search, CancellationToken cancellationToken = default);
    Task<EnrollmentRecord> ConfirmAsync(ConfirmEnrollmentRequest request, CancellationToken cancellationToken = default);
}

public sealed class EnrollmentService(IStudentRepository students, ISubjectRepository subjects) : IEnrollmentService
{
    public async Task<List<SubjectDto>> GetAvailableSubjectsAsync(Semester? semester, string? academicYear, string? search, CancellationToken cancellationToken = default)
    {
        var data = await subjects.GetAvailableAsync(semester, academicYear, search, cancellationToken);
        return data.Select(s => new SubjectDto(s.Id, s.CourseCode, s.Title, s.CreditUnits, s.AvailableSlots, s.Schedule, s.Semester, s.AcademicYear)).ToList();
    }

    public async Task<EnrollmentRecord> ConfirmAsync(ConfirmEnrollmentRequest request, CancellationToken cancellationToken = default)
    {
        var student = await students.GetByIdAsync(request.StudentId, cancellationToken) ?? throw new InvalidOperationException("Student not found.");
        if (student.EnrollmentStatus != EnrollmentStatus.Verified && student.EnrollmentStatus != EnrollmentStatus.SubjectsSelected) throw new InvalidOperationException("Student must be verified before enrollment.");
        var selected = new List<Subject>();
        foreach (var id in request.SubjectIds.Distinct()) selected.Add(await subjects.GetByIdAsync(id, cancellationToken) ?? throw new InvalidOperationException("Subject not found."));
        var enrollment = new EnrollmentRecord { StudentId = student.Id, Semester = request.Semester, AcademicYear = request.AcademicYear, TotalUnits = selected.Sum(s => s.CreditUnits), SlipNumber = $"IDSC-{DateTime.UtcNow:yyyyMMddHHmmss}" };
        foreach (var subject in selected) enrollment.Subjects.Add(new EnrollmentSubject { EnrollmentRecord = enrollment, SubjectId = subject.Id });
        student.Enrollments.Add(enrollment);
        student.EnrollmentStatus = EnrollmentStatus.Enrolled;
        await students.SaveChangesAsync(cancellationToken);
        return enrollment;
    }
}
