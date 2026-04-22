using Microsoft.EntityFrameworkCore;
using CarroFabricante.Models;

namespace CarroFabricante.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Carro> Carros { get; set; }
    public DbSet<Fabricante> Fabricantes { get; set; }
}