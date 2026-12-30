
using MediaLib.Shared.DTOs.Auteurs;
using System.Net.Http.Json;

namespace MediaLib.Web.Services;

public class AuteurApiService
{
    private readonly HttpClient _http;

    public AuteurApiService(HttpClient http)
    {
        _http = http;
    }

    // Récupérer tous les auteurs
    public async Task<List<AuteurDto>> GetAuteursAsync()
    {
        return await _http.GetFromJsonAsync<List<AuteurDto>>(
            "api/auteurs") ?? new List<AuteurDto>();
    }

    // Ajouter un nouvel auteur
    public async Task<(bool Success, string Message)> AjouterAuteurAsync(
        CreateAuteurDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/auteurs", dto);

        if (response.IsSuccessStatusCode)
            return (true, "Auteur ajouté avec succès.");

        return (false,
            $"Erreur lors de l'ajout de l'auteur. Code HTTP : {(int)response.StatusCode}");
    }

    // Modifier un auteur existant
    public async Task<(bool Success, string Message)> ModifierAuteurAsync(
        int id,
        UpdateAuteurDto dto)
    {
        var response = await _http.PutAsJsonAsync(
            $"api/auteurs/{id}", dto);

        if (response.IsSuccessStatusCode)
            return (true, "Auteur modifié avec succès.");

        return (false,
            $"Erreur lors de la modification de l'auteur. Code HTTP : {(int)response.StatusCode}");
    }

    // Supprimer un auteur
    public async Task<(bool Success, string Message)> SupprimerAuteurAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/auteurs/{id}");

        if (response.IsSuccessStatusCode)
            return (true, "Auteur supprimé avec succès.");

        return (false,
            $"Erreur lors de la suppression de l'auteur. Code HTTP : {(int)response.StatusCode}");
    }
}
