using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEMS.Application.Services;
using SEMS.Domain.Interfaces;

namespace SEMS.Web.ApiControllers;

[ApiController, Route("api/students"), Authorize]
public sealed class StudentsApiController(IStudentService students, IFileStorageService files) : ControllerBase
{
    [HttpPost("upload-docs")]
    public async Task<IActionResult> UploadDocs([FromForm] Guid studentId, [FromForm] string documentType, [FromForm] IFormFile file)
    {
        var path = await files.SaveAsync(file.OpenReadStream(), file.FileName, "documents");
        await students.UploadDocumentAsync(studentId, documentType, file.FileName, path);
        return Ok(new { message = "Document uploaded for review.", path });
    }
}
