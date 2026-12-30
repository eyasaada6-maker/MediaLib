
using System.ComponentModel.DataAnnotations;

namespace MediaLib.Api.Models;

public class Emprunt
{
    public int Id { get; set; }

    // Borrowed book
    public int LivreId { get; set; }
    public Livre Livre { get; set; } = null!;

    // Member who borrowed the book
    [Required]
    public string UtilisateurId { get; set; } = string.Empty;
    public Utilisateur Utilisateur { get; set; } = null!;

    public DateTime DateEmprunt { get; set; }

    public DateTime DateRetourPrevue { get; set; }

    public DateTime? DateRetourEffective { get; set; }
}
