using ZealandLokaleBookinger.DBMethods;
using ZealandLokaleBookinger.Models;
using ZealandLokaleBookinger.Repositories;
using ZealandLokaleBookinger.Services;
using Microsoft.AspNetCore.Authentication.Cookies;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();



builder.Services.AddScoped<IRepository<Room>, RoomsRepository>();
builder.Services.AddScoped<IService<Room>, RoomsService>();

builder.Services.AddScoped<IRepository<Users>, UsersRepository>();
builder.Services.AddScoped<IService<Users>, UsersService>();

builder.Services.AddScoped<DBMethodsBooking>();
builder.Services.AddScoped<DBMethodsBookingJoin>();
builder.Services.AddScoped<DBMethodsUser>();
builder.Services.AddScoped<DBMethodsRoom>();

builder.Services.AddScoped<IRepository<Booking>, BookingRepository>();
builder.Services.AddScoped<IService<Booking>, BookingService>();

builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/LogInPage/LogInForm";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
