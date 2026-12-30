
using System.ComponentModel.DataAnnotations;

namespace MediaLib.Api.Models;

public class Categorie
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Libelle { get; set; } = string.Empty;
}
