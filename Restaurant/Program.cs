using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Restaurant.Data;
using Restaurant.Models;
using Restaurant.Models.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMvc();

builder.Services.AddScoped<IRepository<MasterMenus>, MasterMenuRepository>();
builder.Services.AddScoped<IRepository<MasterCategoryMenus>,MasterCategoryMenuRepository>();
builder.Services.AddScoped<IRepository<MasterItemMenus>, MasterItemMenuRepository>();
builder.Services.AddScoped<IRepository<MasterOffers>, MasteroffersRepository>();
builder.Services.AddScoped<IRepository<MasterPartners>, MasterPartnersRepository>();
builder.Services.AddScoped<IRepository<MasterServices>, MasterServicesRepository>();
builder.Services.AddScoped<IRepository<MasterSliders>, MasterSlidersRepository>();
builder.Services.AddScoped<IRepository<MasterWorkingHours>, MasterWorkingHoursRepository>();
builder.Services.AddScoped<IRepository<MasterSocialMedia>, MasterSocialMediaRepository>();
builder.Services.AddScoped<IRepository<SystemSettings>, SystemSettingsRepository>();
builder.Services.AddScoped<IRepository<TransactionBookTables>, TransactionBookTablesRepository>();
builder.Services.AddScoped<IRepository<TransactionContactUs>, TransactionContactUsRepository>();
builder.Services.AddScoped<IRepository<TransactionNewsletters>, TransactionNewslettersRepository>();
builder.Services.AddScoped<IRepository<MasterContactUs>, MasterContactUsRepository>();
builder.Services.AddScoped<IRepository<MasterWhatPeopleSay>, MasterWhatpeoplesayRepository>();
builder.Services.AddIdentity<IdentityUser, IdentityRole>().AddEntityFrameworkStores<AppDbContext>();


builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Admin/Account/Login";
    options.AccessDeniedPath = "/Admin/Account/AccessDenied";
});

var configuration = builder.Configuration;


builder.Services.Configure<IdentityOptions>(x=>
{
    x.Password.RequireUppercase = false;
    x.Password.RequireLowercase = false;
    x.Password.RequireDigit = false;
    x.Password.RequireNonAlphanumeric = false;
    x.Password.RequiredLength = 3;
    x.Password.RequiredUniqueChars = 0;
});

builder.Services.AddDbContext<AppDbContext>(x =>
{
    x.UseSqlServer(builder.Configuration.GetConnectionString("SqlCon"));
});

var app = builder.Build();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();



app.UseStaticFiles();

app.MapControllerRoute(name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");



app.Run();
