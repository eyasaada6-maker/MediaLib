
using System.ComponentModel.DataAnnotations;

namespace MediaLib.Shared.DTOs.Auth;

public class ModifierProfilDto
{
    [Required]
    [StringLength(50)]
    public string Nom { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Prenom { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}
