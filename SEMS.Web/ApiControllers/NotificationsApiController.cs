using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SEMS.Web.ApiControllers;

[ApiController, Route("api/notifications"), Authorize]
public sealed class NotificationsApiController : ControllerBase
{
    [HttpGet] public IActionResult List() => Ok(Array.Empty<object>());
}
