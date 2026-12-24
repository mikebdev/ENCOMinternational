using EncomDashboardCore.Data;
using Microsoft.AspNetCore.Builder;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System;
//using Serilog;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// 1. Add services to the container 
builder.Services.AddControllersWithViews();

// Add SQLite DbContext
builder.Services.AddDbContext<EncomDashboardCoreDBcontext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 1. Register services with the Dependency Injection (DI) container
//builder.Services.AddRazorPages(); // Use .AddControllersWithViews() for MVC


var app = builder.Build();

// 2. Configure the HTTP request pipeline (Formerly Configure)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

//app.UseAuthentication(); 
app.UseAuthorization();

// 3. Map endpoints (Replaces app.UseEndpoints)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();