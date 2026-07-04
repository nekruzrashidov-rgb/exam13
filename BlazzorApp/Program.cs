using Application.Interfaces.Repository;
using Application.Interfaces.Services;
using Application.Services;
using BlazzorApp.Components.Interfaces;
using BlazzorApp.Components.Pages;
using BlazzorApp.Components.Services;
using Infrastructure.Persistense;
using Infrastructure.Persistense.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Ин сатрро дар байни дигар builder.Services-ҳо илова кун
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5078/") });

builder.Services.AddMemoryCache();

// Регистрацияи AuthService барои Frontend

builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<ILessonRepository, LessonRepository>();

builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<ILessonServiceClient, LessonServiceClient>();
builder.Services.AddScoped<IAuthServiceClient, AuthServiceClient>();
builder.Services.AddScoped<IEnrollmentServiceClient, EnrollmentServiceClient>();
builder.Services.AddScoped<IDashboardServiceClient, DashboardServiceClient>();

builder.Services.AddSingleton<AppState>();


builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<BlazzorApp.Components.App>() // Номи лоиҳаатро тафтиш кун
    .AddInteractiveServerRenderMode();


app.Run();