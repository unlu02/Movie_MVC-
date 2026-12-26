using APP.Authentication.Services;
using APP.Domain;
using APP.Models;
using APP.Services;
using CORE.Authentication.Services;
using CORE.Services;
using CORE.Session.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<DbContext,Db>(
    options => options.UseSqlite(
        builder.Configuration.GetConnectionString("Db")));

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<DbContext, Db>();



builder.Services.AddScoped<
    IService<UserRequest, UserResponse>,
    UserService>();

builder.Services.AddScoped<
    IService<StatusRequest, StatusResponse>,
    StatusService>();

builder.Services.AddScoped<
    IService<RoleRequest, RoleResponse>,
    RoleService>();

builder.Services.AddScoped<
    IService<MovieRequest, MovieResponse>,
    MovieService>();

builder.Services.AddScoped<
    IService<DirectorRequest, DirectorResponse>,
    DirectorService>();

builder.Services.AddScoped<
    IService<GenreRequest, GenreResponse>,
    GenreService>();

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<ICookieAuthService, CookieAuthService>();

builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        // changed from /Auth/Login to /Login since route will be changed for action
        options.AccessDeniedPath = "/Login";
        // changed from /Auth/Login to /Login since route will be changed for action
        options.ExpireTimeSpan = TimeSpan.FromHours(1);
        options.SlidingExpiration = true;
    });


builder.Services.AddSession(config =>
{
    config.IdleTimeout = TimeSpan.FromMinutes(30);
});
builder.Services.AddScoped<SessionService>();

builder.Services.AddScoped<UserSessionService>();
builder.Services.AddScoped<MovieSessionService>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
