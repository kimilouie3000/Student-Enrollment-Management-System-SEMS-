using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEMS.Application.DTOs;
using SEMS.Application.Services;
using SEMS.Domain.Interfaces;
using SEMS.Infrastructure.Data;
using System.Security.Claims;

namespace SEMS.Web.Controllers;

[Authorize(Roles = "Student")]
public sealed class StudentController(IStudentService students, IEnrollmentService enrollment, IFileStorageService files, ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Dashboard() => View(await students.GetDashboardAsync(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty));
    public IActionResult UploadDocuments() => View();
    [HttpPost]
    public async Task<IActionResult> UploadDocuments(Guid studentId, string documentType, IFormFile file)
    {
        var path = await files.SaveAsync(file.OpenReadStream(), file.FileName, "documents");
        await students.UploadDocumentAsync(studentId, documentType, file.FileName, path);
        TempData["Success"] = "Document uploaded for registrar review.";
        return RedirectToAction(nameof(UploadDocuments));
    }
    public IActionResult SubmitPayment() => View();
    public async Task<IActionResult> Enrollment(string? search) => View(await enrollment.GetAvailableSubjectsAsync(null, "2026-2027", search));
    [HttpPost]
    public async Task<IActionResult> Enrollment(Guid studentId, List<Guid> subjectIds)
    {
        var record = await enrollment.ConfirmAsync(new ConfirmEnrollmentRequest(studentId, SEMS.Domain.Enums.Semester.First, "2026-2027", subjectIds));
        return RedirectToAction(nameof(EnrollmentSlip), new { id = record.Id });
    }
    public async Task<IActionResult> EnrollmentSlip(Guid id) => View(await db.EnrollmentRecords.FindAsync(id));
    public IActionResult Notifications() => View();
    public IActionResult Profile() => View();
}
