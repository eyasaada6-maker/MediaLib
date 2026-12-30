
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MediaLib.Api.Models;

public class Utilisateur : IdentityUser
{
    [Required]
    [StringLength(50)]
    public string Nom { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Prenom { get; set; } = string.Empty;

    public DateTime DateInscription { get; set; } = DateTime.UtcNow;


    public ICollection<Emprunt> Emprunts { get; set; }
    = new List<Emprunt>();

    public ICollection<RefreshToken> RefreshTokens { get; set; }
    = new List<RefreshToken>();
}
