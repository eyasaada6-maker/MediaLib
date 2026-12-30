
using System.ComponentModel.DataAnnotations;

namespace MediaLib.Shared.DTOs.Auteurs;

public class CreateAuteurDto
{
    [Required]
    [StringLength(100)]
    public string Nom { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Prenom { get; set; } = string.Empty;

    public string? Biographie { get; set; }
}
