using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using PerQytetin.Api.Business.Engagement.Contracts;
using PerQytetin.Api.Business.Operations;
using PerQytetin.Api.Business.Operations.Policies;
using PerQytetin.Api.Business.Operations.Services;
using PerQytetin.Api.Business.Reporting;
using PerQytetin.Api.Business.Shared;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Operations.Seeders;
using PerQytetin.Api.Data.Reporting;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.Middleware;
using PerQytetin.Api.Presentation.Engagement;
using PerQytetin.Api.Presentation.Operations;
using PerQytetin.Api.Presentation.Reporting;
using PerQytetin.Api.Presentation.Shared;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder
    .Services.AddIdentityCore<ApplicationUser>()
    .AddRoles<IdentityRole<int>>()
    .AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default"))
);

builder
    .Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddRoles<IdentityRole<int>>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddSignInManager();

builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme).AddIdentityCookies();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "PerQytetin.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;

    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});

builder
    .Services.AddAuthorizationBuilder()
    .AddPolicy(AppPolicies.Citizen, policy => policy.RequireRole(AppRoles.Citizen))
    .AddPolicy(AppPolicies.Staff, policy => policy.RequireRole(AppRoles.Staff))
    .AddPolicy(AppPolicies.Admin, policy => policy.RequireRole(AppRoles.Admin))
    .AddPolicy(
        AppPolicies.StaffOrAdmin,
        policy => policy.RequireRole(AppRoles.Staff, AppRoles.Admin)
    );

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<UserService>();

// Shqyrtimi & Zgjidhja
builder.Services.AddScoped<IOperationsFacade, OperationsFacade>();

builder.Services.AddScoped<IOperationsMetrics, OperationsMetrics>();

builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IAssignmentService, AssignmentService>();
builder.Services.AddScoped<IWorkNoteService, WorkNoteService>();
builder.Services.AddScoped<IQueueService, QueueService>();

builder.Services.AddScoped<StatusService>();
builder.Services.AddScoped<StatusTransitionPolicy>();
builder.Services.AddScoped<StatusChangeService>();

// Abonimet & Agregimi (Engagement)
builder.Services.AddEngagementModule();
builder.Services.AddScoped<ReportCatalog>();
builder.Services.AddScoped<IReportFacade, ReportFacade>();
builder.Services.AddScoped<IReportCatalog>(provider =>
    provider.GetRequiredService<IReportFacade>()
);
builder.Services.AddScoped<PhotoStorage>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<ReportPhotoService>();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var webRoot = app.Environment.WebRootPath;
if (string.IsNullOrWhiteSpace(webRoot))
{
    webRoot = Path.Combine(app.Environment.ContentRootPath, "wwwroot");
}

Directory.CreateDirectory(webRoot);
app.UseStaticFiles(new StaticFileOptions { FileProvider = new PhysicalFileProvider(webRoot) });

app.UseAuthentication();
app.UseAuthorization();

app.MapGroup("/api/auth").WithTags("Auth").MapAuthEndpoints();
app.MapGroup("/api/users")
    .WithTags("Users")
    .RequireAuthorization(AppPolicies.Admin)
    .MapUserEndpoints();

// Shqyrtimi & Zgjidhja
app.MapGroup("/api/departments").WithTags("Departments").MapDepartmentEndpoints();
app.MapGroup("/api/assignments").WithTags("Assignments").MapAssignmentEndpoints();
app.MapGroup("/api/queue").WithTags("Queue").MapQueueEndpoints();
app.MapGroup("/api/status").WithTags("Status").MapStatusEndpoints();
app.MapGroup("/api/work-notes").WithTags("WorkNotes").MapWorkNoteEndpoints();

// Abonimet & Agregimi
app.MapEngagementEndpoints();
app.MapReportEndpoints();
app.MapCategoryEndpoints();
app.MapReportPhotoEndpoints();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();

    await RoleSeeder.SeedAsync(roleManager);
    await DepartmentSeeder.SeedAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>());

    if (app.Environment.IsDevelopment())
    {
        await DemoCategorySeeder.SeedAsync(
            scope.ServiceProvider.GetRequiredService<AppDbContext>()
        );

        await DemoUserSeeder.SeedAsync(
            scope.ServiceProvider.GetRequiredService<AppDbContext>(),
            scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>(),
            app.Configuration,
            scope.ServiceProvider.GetRequiredService<ILogger<Program>>()
        );

        await DemoReportSeeder.SeedAsync(
            scope.ServiceProvider.GetRequiredService<AppDbContext>(),
            scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>()
        );

        await WorkNoteSeeder.SeedAsync(
            scope.ServiceProvider.GetRequiredService<AppDbContext>(),
            scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>()
        );
    }
}

app.Run();
