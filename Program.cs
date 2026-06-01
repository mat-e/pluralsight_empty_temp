using Microsoft.EntityFrameworkCore;

using pluralsight_empty_temp.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
//builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("PieShopDb"));
// Program.cs

var connectionString = builder.Configuration.GetConnectionString("PieShopDb");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IPieRepository, PieRepository>();

builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();


var app = builder.Build();

// DataSeeder.Initialize(app.Services);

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
