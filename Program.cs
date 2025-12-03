using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SenaVueIntegration.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<SenaVueIntegrationContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SenaVueIntegrationContext") ?? throw new InvalidOperationException("Connection string 'SenaVueIntegrationContext' not found.")));

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Tareas}/{action=Index}/{id?}");

app.Run();
