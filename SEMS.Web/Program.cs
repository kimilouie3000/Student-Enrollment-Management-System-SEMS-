using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using SEMS.Application.Services;
using SEMS.Domain.Entities;
using SEMS.Domain.Interfaces;
using SEMS.Infrastructure.Data;
using SEMS.Infrastructure.Email;
using SEMS.Infrastructure.FileStorage;
using SEMS.Infrastructure.Identity;
using SEMS.Infrastructure.Pdf;
using SEMS.Infrastructure.Repositories;

Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateLogger();
var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();

builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => { options.SignIn.RequireConfirmedAccount = false; options.Password.RequiredLength = 8; }).AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();
var jwtKey = builder.Configuration["Jwt:Key"]!;
builder.Services.AddAuthentication().AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
{
    options.TokenValidationParameters = new TokenValidationParameters { ValidateIssuer = true, ValidateAudience = true, ValidateIssuerSigningKey = true, ValidIssuer = builder.Configuration["Jwt:Issuer"], ValidAudience = builder.Configuration["Jwt:Audience"], IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)) };
});
builder.Services.AddAuthorization(options => { options.AddPolicy("StudentOnly", p => p.RequireRole("Student")); options.AddPolicy("RegistrarOnly", p => p.RequireRole("Registrar", "Admin")); });
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
builder.Services.AddScoped<IEmailSender, ConsoleEmailSender>();
builder.Services.AddScoped<IPdfService, HtmlPdfService>();
builder.Services.AddScoped<IFileStorageService>(sp => new LocalFileStorageService(builder.Environment.WebRootPath));

var app = builder.Build();
if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/Home/Error");
app.UseSwagger();
app.UseSwaggerUI();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
await SeedAsync(app.Services);
app.Run();

static async Task SeedAsync(IServiceProvider services)
{
    using var scope = services.CreateScope();
    var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    foreach (var role in new[] { "Admin", "Registrar", "Student" }) if (!await roles.RoleExistsAsync(role)) await roles.CreateAsync(new IdentityRole(role));
    var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await CreateUserAsync(users, db, "registrar@idsc.edu.ph", "Registrar User", "Registrar", "Admin@12345", null);
    var studentUser = await CreateUserAsync(users, db, "student@idsc.edu.ph", "Demo Student", "Student", "Student@12345", "2026-0001");
    await db.SaveChangesAsync();
}

static async Task<ApplicationUser> CreateUserAsync(UserManager<ApplicationUser> users, ApplicationDbContext db, string email, string name, string role, string password, string? studentNumber)
{
    var user = await users.FindByEmailAsync(email) ?? new ApplicationUser { UserName = email, Email = email, DisplayName = name, EmailConfirmed = true };
    if (user.Id == default || await users.FindByEmailAsync(email) is null) await users.CreateAsync(user, password);
    if (!await users.IsInRoleAsync(user, role)) await users.AddToRoleAsync(user, role);
    if (studentNumber is not null && !db.Students.Any(s => s.UserId == user.Id)) db.Students.Add(new Student { UserId = user.Id, StudentNumber = studentNumber, FirstName = "Demo", LastName = "Student", Email = email });
    return user;
}
