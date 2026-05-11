using SEMS.Domain.Enums;

namespace SEMS.Application.DTOs;

public sealed record RegisterStudentRequest(string StudentNumber, string FirstName, string LastName, string Email, string Password, string ConfirmPassword);
public sealed record LoginRequest(string Email, string Password, bool RememberMe);
public sealed record StudentDashboardDto(string StudentNumber, string FullName, EnrollmentStatus EnrollmentStatus, PaymentStatus PaymentStatus, int UploadedDocuments, IReadOnlyList<NotificationDto> Notifications);
public sealed record NotificationDto(string Title, string Message, NotificationType Type, DateTime CreatedAtUtc);
public sealed record SubmitPaymentRequest(Guid StudentId, decimal AmountPaid, DateTime TransactionDate, string ProofFilePath);
public sealed record SubjectDto(Guid Id, string CourseCode, string Title, int CreditUnits, int Slots, string Schedule, Semester Semester, string AcademicYear);
public sealed record ConfirmEnrollmentRequest(Guid StudentId, Semester Semester, string AcademicYear, IReadOnlyList<Guid> SubjectIds);
public sealed record EnrollmentSlipDto(string SlipNumber, string StudentNumber, string StudentName, string AcademicYear, Semester Semester, int TotalUnits, DateTime EnrollmentDateUtc, IReadOnlyList<SubjectDto> Subjects);
public sealed record AdminDashboardDto(int TotalStudents, int PendingPayments, int VerifiedStudents, int EnrolledStudents, int AvailableSubjects);
