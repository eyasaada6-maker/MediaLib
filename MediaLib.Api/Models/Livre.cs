
using System.ComponentModel.DataAnnotations;

namespace MediaLib.Api.Models;

public class Livre
{
    public int Id { get; set; }
    public DateTime DateAjout { get; set; } = DateTime.UtcNow;

    [Required]
    [StringLength(200)]
    public string Titre { get; set; } = string.Empty;

    [Required]
    [StringLength(13, MinimumLength = 10)]
    public string ISBN { get; set; } = string.Empty;

    public string? Resume { get; set; }

    public int AnneePublication { get; set; }

    [Range(0, int.MaxValue)]
    public int NombreExemplaires { get; set; }

    [Range(0, int.MaxValue)]
    public int NombreDisponibles { get; set; }

    public string? CouvertureUrl { get; set; }

    // Foreign keys
    public int AuteurId { get; set; }
    public int CategorieId { get; set; }

    // Navigation properties
    public Auteur Auteur { get; set; } = null!;
    public Categorie Categorie { get; set; } = null!;

    public ICollection<Emprunt> Emprunts { get; set; }
        = new List<Emprunt>();
}
