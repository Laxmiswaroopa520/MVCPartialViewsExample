using HospitalAppPassingDataToViewsStronglyTypedViews.Data;
using Microsoft.EntityFrameworkCore;                // it is useful for working of useinmemorydatabase() :: installed another module
    

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<HospitalContext>(options =>
    options.UseInMemoryDatabase("HospitalDb")); // In-memory for demo       //microsoft.entityframework.InMemory

var app = builder.Build();

// Seed sample data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<HospitalContext>();
    DbSeeder.Seed(db);
}

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Doctor}/{action=Index}/{id?}");

app.Run();



/*Patients can:

View list of doctors

Book an appointment

See success message

View appointment history

Admin dashboard with stats

This gives many opportunities to use ViewBag, ViewData, TempData, ViewModel, Model List, dynamic, and strongly typed views.*/