
using System.ComponentModel.DataAnnotations;

namespace MediaLib.Shared.DTOs.Emprunts;

public class CreateEmpruntDto
{
    [Range(1, int.MaxValue)]
    public int LivreId { get; set; }
}
