
using System.ComponentModel.DataAnnotations;

namespace MediaLib.Api.Models;

public class RefreshToken
{
    public int Id { get; set; }

    [Required]
    public string TokenHash { get; set; } = string.Empty;

    [Required]
    public string UtilisateurId { get; set; } = string.Empty;

    public Utilisateur Utilisateur { get; set; } = null!;

    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    public DateTime DateExpiration { get; set; }

    public DateTime? DateRevocation { get; set; }

    public bool EstRevoque => DateRevocation.HasValue;
}
