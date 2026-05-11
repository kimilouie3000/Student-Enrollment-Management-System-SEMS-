using System.Text;
using SEMS.Domain.Entities;
using SEMS.Domain.Interfaces;

namespace SEMS.Infrastructure.Pdf;

public sealed class HtmlPdfService : IPdfService
{
    public Task<byte[]> GenerateEnrollmentSlipAsync(EnrollmentRecord enrollment, CancellationToken cancellationToken = default)
    {
        var html = new StringBuilder();
        html.AppendLine("<h1>INFOTECH DEVELOPMENT SYSTEM COLLEGES, INC.</h1><h2>Enrollment Slip</h2>");
        html.AppendLine($"<p>Slip: {enrollment.SlipNumber}</p><p>Date: {enrollment.EnrollmentDateUtc:u}</p>");
        html.AppendLine($"<p>Total Units: {enrollment.TotalUnits}</p><p>Registrar Signature: ____________________</p>");
        return Task.FromResult(Encoding.UTF8.GetBytes(html.ToString()));
    }
}
