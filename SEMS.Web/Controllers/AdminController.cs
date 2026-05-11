using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SEMS.Domain.Entities;
using SEMS.Infrastructure.Data;

namespace SEMS.Web.Controllers;

[Authorize(Roles = "Registrar,Admin")]
public sealed class AdminController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Dashboard()
    {
        ViewBag.TotalStudents = await db.Students.CountAsync();
        ViewBag.PendingPayments = await db.Payments.CountAsync(p => p.Status == Domain.Enums.PaymentStatus.PendingVerification);
        ViewBag.EnrolledStudents = await db.Students.CountAsync(s => s.EnrollmentStatus == Domain.Enums.EnrollmentStatus.Enrolled);
        ViewBag.AvailableSubjects = await db.Subjects.CountAsync();
        return View();
    }
    public async Task<IActionResult> VerificationQueue() => View(await db.Payments.Include(p => p.Student).Where(p => p.Status == Domain.Enums.PaymentStatus.PendingVerification).ToListAsync());
    [HttpPost] public async Task<IActionResult> ApprovePayment(Guid id) { var p = await db.Payments.Include(x => x.Student).FirstAsync(x => x.Id == id); p.Status = Domain.Enums.PaymentStatus.Approved; p.VerifiedAtUtc = DateTime.UtcNow; p.Student.EnrollmentStatus = Domain.Enums.EnrollmentStatus.Verified; await db.SaveChangesAsync(); return RedirectToAction(nameof(VerificationQueue)); }
    public async Task<IActionResult> Students(string? q) => View(await db.Students.Where(s => string.IsNullOrWhiteSpace(q) || s.StudentNumber.Contains(q) || s.Email.Contains(q)).ToListAsync());
    public async Task<IActionResult> Subjects() => View(await db.Subjects.ToListAsync());
    [HttpPost] public async Task<IActionResult> AddSubject(Subject subject) { db.Subjects.Add(subject); await db.SaveChangesAsync(); return RedirectToAction(nameof(Subjects)); }
    public async Task<IActionResult> EnrollmentRecords() => View(await db.EnrollmentRecords.Include(e => e.Student).ToListAsync());
    public IActionResult Reports() => View();
}
