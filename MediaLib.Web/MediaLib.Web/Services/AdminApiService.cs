
using System.Net.Http.Json;

namespace MediaLib.Web.Services;

public class AdminApiService
{
    private readonly HttpClient _http;

    public AdminApiService(HttpClient http)
    {
        _http = http;
    }

    // Récupérer tous les utilisateurs
    public async Task<List<UtilisateurAdminDto>> GetUtilisateursAsync()
    {
        var response = await _http.GetAsync("api/admin/utilisateurs");

        if (!response.IsSuccessStatusCode)
        {
            return new List<UtilisateurAdminDto>();
        }

        return await response.Content
            .ReadFromJsonAsync<List<UtilisateurAdminDto>>()
            ?? new List<UtilisateurAdminDto>();
    }

    // Désactiver un utilisateur
    public async Task<(bool Success, string Message)> DesactiverUtilisateurAsync(
        string id)
    {
        var response = await _http.PutAsync(
            $"api/admin/utilisateurs/{id}/desactiver",
            null
        );

        return await LireResultatAsync(response);
    }

    // Réactiver un utilisateur
    public async Task<(bool Success, string Message)> ActiverUtilisateurAsync(
        string id)
    {
        var response = await _http.PutAsync(
            $"api/admin/utilisateurs/{id}/activer",
            null
        );

        return await LireResultatAsync(response);
    }

    // Modifier le rôle d'un utilisateur
    public async Task<(bool Success, string Message)> ModifierRoleAsync(
        string id,
        string role)
    {
        var response = await _http.PutAsJsonAsync(
            $"api/admin/utilisateurs/{id}/role",
            new { Role = role }
        );

        return await LireResultatAsync(response);
    }

    // Lire le résultat de l'API
    private static async Task<(bool Success, string Message)> LireResultatAsync(
        HttpResponseMessage response)
    {
        var contenu = await response.Content.ReadAsStringAsync();

        if (response.IsSuccessStatusCode)
        {
            return (true, contenu);
        }

        return (false,
            $"Erreur HTTP {(int)response.StatusCode} : {contenu}");
    }
}

// DTO pour afficher les utilisateurs dans l'administration
public class UtilisateurAdminDto
{
    public string Id { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DateInscription { get; set; }
    public List<string> Roles { get; set; } = new();
    public bool EstDesactive { get; set; }
}
