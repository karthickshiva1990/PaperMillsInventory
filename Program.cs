using AspNetCoreHero.ToastNotification;
using AspNetCoreHero.ToastNotification.Extensions;
using AspNetCoreHero.ToastNotification.Notyf.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using PaperMillsInventory.ApplicationDbContext;
using PaperMillsInventory.Common;
using PaperMillsInventory.Helper.EmailHelper;
using PaperMillsInventory.Mapper;
using PaperMillsInventory.Models.Entity.Account;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Service.Account;
using System.Net;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddNotyf(a =>
{
    a.DurationInSeconds = 10;
    a.IsDismissable = true;
    a.Position = NotyfPosition.BottomCenter;
});

builder.Services.AddAutoMapper(typeof(MapperProfile));

//builder.Services.ConfigureApplicationCookie(a =>
//    {
//        var newCookie = new CookieBuilder();
//        newCookie.Name = "PaperMills";
//        a.LoginPath = new PathString("/Account/Login");
//        a.AccessDeniedPath = new PathString("/Account/AccessDenied");
//        a.Cookie = newCookie;
//        a.ExpireTimeSpan = TimeSpan.FromSeconds(20);
//        a.SlidingExpiration = true;
//    }
//);
var sessionSettings = builder.Configuration
.GetSection("SessionSettings")
.Get<SessionSettings>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "Cookies";
    options.DefaultSignInScheme = "Cookies";
    options.DefaultChallengeScheme = "Cookies";
})
.AddCookie("Cookies", options =>
{
   // options.LoginPath = "/Account/Login";
  //  options.AccessDeniedPath = "/Account/AccessDenied";
   // options.ExpireTimeSpan = TimeSpan.FromMinutes(sessionSettings!.IdleTimeoutMinutes);
   // options.SlidingExpiration = true;
});



// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddRazorPages().AddRazorRuntimeCompilation();
builder.Services.AddDbContext<DatabaseContext>(a => a.UseSqlServer(builder.Configuration.GetConnectionString("constring")));

builder.Services.AddScoped<IEmailSendMethod, EmailSendMethod>();
//builder.Services.AddScoped<IAuthorizationHandler, AdminObserverRequirementHandler>();

var types = Assembly.GetExecutingAssembly().GetTypes().Where(x => x.IsClass && !x.IsAbstract && x.Name.EndsWith("Service"));

foreach (var ServiceType in types)
{
    var iServiceType = ServiceType.GetInterfaces().FirstOrDefault(x => x.Name == $"I{ServiceType.Name}");

    if (iServiceType != null)
    {
        builder.Services.AddScoped(iServiceType, ServiceType);
    }
}

builder.Services.Configure<EmailInformationViewModel>(builder.Configuration.GetSection("EmailSettings"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseNotyf();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}");


app.Run();
