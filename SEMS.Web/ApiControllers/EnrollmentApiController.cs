using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SEMS.Application.DTOs;
using SEMS.Application.Services;
using SEMS.Domain.Interfaces;
using SEMS.Infrastructure.Data;

namespace SEMS.Web.ApiControllers;

[ApiController, Route("api/enrollment"), Authorize]
public sealed class EnrollmentApiController(IEnrollmentService enrollment, ApplicationDbContext db, IPdfService pdf) : ControllerBase
{
    [HttpGet("available-subjects")] public async Task<IActionResult> Available(string? academicYear, string? search) => Ok(await enrollment.GetAvailableSubjectsAsync(null, academicYear, search));
    [HttpPost("confirm")] public async Task<IActionResult> Confirm(ConfirmEnrollmentRequest request) => Ok(await enrollment.ConfirmAsync(request));
    [HttpGet("slip/{id:guid}")]
    public async Task<IActionResult> Slip(Guid id)
    {
        var record = await db.EnrollmentRecords.Include(e => e.Student).Include(e => e.Subjects).ThenInclude(es => es.Subject).FirstOrDefaultAsync(e => e.Id == id);
        if (record is null) return NotFound();
        return File(await pdf.GenerateEnrollmentSlipAsync(record), "text/html", $"{record.SlipNumber}.html");
    }
}
