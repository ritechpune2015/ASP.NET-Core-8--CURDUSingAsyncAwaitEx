using CURDUSingAsyncAwaitEx.Models;
using CURDUSingAsyncAwaitEx.Respositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
var scon = builder.Configuration.GetConnectionString("scon");
builder.Services.AddDbContextPool<CompanyContext>(opt=>opt.UseSqlServer(scon));

builder.Services.AddScoped<IProduct, ProductRepo>();



var app = builder.Build();
app.MapDefaultControllerRoute();
app.Run();
