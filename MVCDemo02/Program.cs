using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MVCDemo03.Contexts;
using MVCDemo03.Controllers;
using MVCDemo03.Profils;
using MVCDemo03.Repositories.Classes;
using MVCDemo03.Repositories.Interfeses;
using MVCDemo03.Services.Classes;
using MVCDemo03.Services.Interfaces;
using MVCDemo03.ViewModels.Analytical;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// register service in DI Container
builder.Services.AddDbContext<GymDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    //options.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings")["DefaultConnection"]);
    //options.UseSqlServer(builder.Configuration["ConnectionStrings:DefaultConnection"]);

});

builder.Services.AddScoped<IPlanRepository, PlanRepository>();
builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<IPlanService , PlanService>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<ITrainerServicess, TrainerServicess>();
builder.Services.AddScoped<ITrainerRepositories, TrainerRepository>();
builder.Services.AddAutoMapper(o=>
{
    o.AddProfile<MappingProfile>();
});
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IMembershipServicess, MembershipServicess>();
builder.Services.AddScoped<ISessionServicess, SessionServices>();
builder.Services.AddScoped<ISessionRepository, SessionReposirory>();
builder.Services.AddScoped<IAnalyticalServicess, AnalyticalServisc>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
