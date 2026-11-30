using Microsoft.EntityFrameworkCore;
using SantaNavaja.Data;

var builder = WebApplication.CreateBuilder(args);

// Registrar los servicios de MVC
builder.Services.AddControllersWithViews();

// Registrar el DbContext y la conexión a SQL Server
builder.Services.AddDbContext<SantaNavajaContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ConexionSantaNavaja")));

var app = builder.Build();

// Configurar el manejo de errores
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// Configurar las rutas de la aplicación
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();