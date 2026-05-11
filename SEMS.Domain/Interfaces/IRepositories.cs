using SEMS.Domain.Entities;
using SEMS.Domain.Enums;

namespace SEMS.Domain.Interfaces;

public interface IStudentRepository
{
    Task<Student?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    Task<Student?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Student>> SearchAsync(string? query, CancellationToken cancellationToken = default);
    Task AddAsync(Student student, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface ISubjectRepository
{
    Task<List<Subject>> GetAvailableAsync(Semester? semester, string? academicYear, string? search, CancellationToken cancellationToken = default);
    Task<Subject?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Subject subject, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IFileStorageService { Task<string> SaveAsync(Stream stream, string fileName, string folder, CancellationToken cancellationToken = default); }
public interface IEmailSender { Task SendAsync(string to, string subject, string htmlBody, CancellationToken cancellationToken = default); }
public interface IPdfService { Task<byte[]> GenerateEnrollmentSlipAsync(EnrollmentRecord enrollment, CancellationToken cancellationToken = default); }
