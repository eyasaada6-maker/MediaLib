
namespace MediaLib.Shared.DTOs.Auth;

public class ProfilDto
{
    public string Id { get; set; } = string.Empty;

    public string Nom { get; set; } = string.Empty;

    public string Prenom { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public DateTime DateInscription { get; set; }

    public List<string> Roles { get; set; } = new();
}
