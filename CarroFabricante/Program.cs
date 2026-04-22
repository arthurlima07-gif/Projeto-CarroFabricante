using CarroFabricante.Data;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// PostgreSQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Cultura PT-BR (importante para moeda/valor)
var cultureInfo = new CultureInfo("pt-BR");
CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

var app = builder.Build();

// Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts(); // segurança em produção
}

app.UseHttpsRedirection(); // força HTTPS
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// ROTA PADRÃO (já pode abrir direto Fabricante se quiser)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Fabricante}/{action=Index}/{id?}");

app.Run();