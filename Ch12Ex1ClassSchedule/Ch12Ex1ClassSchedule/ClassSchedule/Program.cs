using Microsoft.EntityFrameworkCore;
using ClassSchedule.Models;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ClassScheduleContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("ClassScheduleContext")));


builder.Services.AddScoped<IClassScheduleUnitOfWork, ClassScheduleUnitOfWork>();

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    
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