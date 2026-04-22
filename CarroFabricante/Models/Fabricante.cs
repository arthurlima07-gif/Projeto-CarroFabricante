using System.ComponentModel.DataAnnotations;

namespace CarroFabricante.Models;

public class Fabricante
{
    public int FabricanteId { get; set; }

    [Required]
    public string Nome { get; set; }

    public string Endereco { get; set; }

    public string Telefone { get; set; }

    public ICollection<Carro>? Carros { get; set; }
}