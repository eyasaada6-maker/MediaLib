
using System.ComponentModel.DataAnnotations;

namespace MediaLib.Shared.DTOs.Livres;

public class CreateLivreDto
{
    [Required]
    [StringLength(200)]
    public string Titre { get; set; } = string.Empty;

    [Required]
    [StringLength(13, MinimumLength = 10)]
    public string ISBN { get; set; } = string.Empty;

    public string? Resume { get; set; }

    [Range(0, 2100)]
    public int AnneePublication { get; set; }

    [Range(0, int.MaxValue)]
    public int NombreExemplaires { get; set; }

    public string? CouvertureUrl { get; set; }

    [Range(1, int.MaxValue)]
    public int AuteurId { get; set; }

    [Range(1, int.MaxValue)]
    public int CategorieId { get; set; }
}
