using APP.Domain;
using APP.Models;
using APP.Services;
using CORE.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<Db>(
    options => options.UseSqlite(
        builder.Configuration.GetConnectionString("Db")));

builder.Services.AddControllersWithViews();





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

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
