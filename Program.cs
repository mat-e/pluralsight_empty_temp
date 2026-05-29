using Microsoft.EntityFrameworkCore;
using pluralsight_empty_temp.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("PieShopDb"));

var app = builder.Build();

DataSeeder.Initialize(app.Services);

//Middleware


if(app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Pie}/{action=List}/{id?}"
).WithStaticAssets();

app.MapStaticAssets();

app.Run();
