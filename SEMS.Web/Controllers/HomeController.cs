using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SEMS.Infrastructure.Data;

namespace SEMS.Web.Controllers;

public sealed class HomeController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Announcements = await db.Announcements.Where(a => a.IsPublished).OrderByDescending(a => a.PostedAtUtc).Take(3).ToListAsync();
        ViewBag.YearStats = await db.Students.GroupBy(s => s.YearLevel).Select(g => new { Year = g.Key, Count = g.Count() }).ToListAsync();
        return View();
    }
    public IActionResult About() => View();
    public IActionResult Courses() => View();
    public IActionResult Admission() => View();
    public IActionResult Contact() => View();
}
