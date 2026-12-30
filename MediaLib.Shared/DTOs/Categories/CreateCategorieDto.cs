
using System.ComponentModel.DataAnnotations;

namespace MediaLib.Shared.DTOs.Categories;

public class CreateCategorieDto
{
    [Required]
    [StringLength(100)]
    public string Libelle { get; set; } = string.Empty;
}
