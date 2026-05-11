using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEMS.Application.DTOs;
using SEMS.Domain.Entities;
using SEMS.Domain.Enums;
using SEMS.Infrastructure.Data;

namespace SEMS.Web.ApiControllers;

[ApiController, Route("api/payments"), Authorize]
public sealed class PaymentsApiController(ApplicationDbContext db) : ControllerBase
{
    [HttpPost("submit")]
    public async Task<IActionResult> Submit(SubmitPaymentRequest request)
    {
        var student = await db.Students.FindAsync(request.StudentId);
        if (student is null) return NotFound(new { message = "Student not found." });
        var payment = new Payment { StudentId = request.StudentId, AmountPaid = request.AmountPaid, TransactionDate = request.TransactionDate, ProofFilePath = request.ProofFilePath };
        student.EnrollmentStatus = EnrollmentStatus.PaymentSubmitted;
        db.Payments.Add(payment);
        await db.SaveChangesAsync();
        return Ok(payment);
    }
}
