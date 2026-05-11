using Microsoft.EntityFrameworkCore;
using SEMS.Domain.Entities;
using SEMS.Domain.Enums;
using SEMS.Domain.Interfaces;
using SEMS.Infrastructure.Data;

namespace SEMS.Infrastructure.Repositories;

public sealed class StudentRepository(ApplicationDbContext db) : IStudentRepository
{
    public Task<Student?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default) => db.Students.Include(s => s.Documents).Include(s => s.Payments).Include(s => s.Enrollments).FirstOrDefaultAsync(s => s.UserId == userId, cancellationToken);
    public Task<Student?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => db.Students.Include(s => s.Documents).Include(s => s.Payments).Include(s => s.Enrollments).ThenInclude(e => e.Subjects).FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    public Task<List<Student>> SearchAsync(string? query, CancellationToken cancellationToken = default) => db.Students.Where(s => string.IsNullOrWhiteSpace(query) || s.StudentNumber.Contains(query) || s.FirstName.Contains(query) || s.LastName.Contains(query) || s.Email.Contains(query)).OrderBy(s => s.LastName).ToListAsync(cancellationToken);
    public async Task AddAsync(Student student, CancellationToken cancellationToken = default) => await db.Students.AddAsync(student, cancellationToken);
    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => db.SaveChangesAsync(cancellationToken);
}

public sealed class SubjectRepository(ApplicationDbContext db) : ISubjectRepository
{
    public Task<List<Subject>> GetAvailableAsync(Semester? semester, string? academicYear, string? search, CancellationToken cancellationToken = default) => db.Subjects.Include(s => s.EnrollmentSubjects).Where(s => (!semester.HasValue || s.Semester == semester) && (string.IsNullOrWhiteSpace(academicYear) || s.AcademicYear == academicYear) && (string.IsNullOrWhiteSpace(search) || s.CourseCode.Contains(search) || s.Title.Contains(search))).OrderBy(s => s.CourseCode).ToListAsync(cancellationToken);
    public Task<Subject?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => db.Subjects.Include(s => s.EnrollmentSubjects).FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    public async Task AddAsync(Subject subject, CancellationToken cancellationToken = default) => await db.Subjects.AddAsync(subject, cancellationToken);
    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => db.SaveChangesAsync(cancellationToken);
}
