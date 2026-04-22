using System.ComponentModel.DataAnnotations;

namespace CarroFabricante.Models;

public class Carro
{
    public int CarroId { get; set; }

    [Required]
    public string Nome { get; set; }

    public string Modelo { get; set; }

    public decimal Valor { get; set; }

    public string Cor { get; set; }

    public string Placa { get; set; }

    public int FabricanteId { get; set; }
    public Fabricante? Fabricante { get; set; }
}