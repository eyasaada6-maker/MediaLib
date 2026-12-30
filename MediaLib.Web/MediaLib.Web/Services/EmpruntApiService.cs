
using MediaLib.Shared.DTOs.Emprunts;
using System.Net.Http.Json;
using System.Text.Json;

namespace MediaLib.Web.Services;

public class EmpruntApiService
{
    private readonly HttpClient _http;

    public EmpruntApiService(HttpClient http)
    {
        _http = http;
    }

    // Consulter les emprunts du membre connecté
    public async Task<List<EmpruntDto>> GetMesEmpruntsAsync()
    {
        var response = await _http.GetAsync("api/emprunts/moi");

        if (!response.IsSuccessStatusCode)
            return new List<EmpruntDto>();

        return await response.Content.ReadFromJsonAsync<List<EmpruntDto>>()
               ?? new List<EmpruntDto>();
    }

    // Consulter tous les emprunts (Bibliothécaire / Admin)
    public async Task<List<EmpruntDto>> GetTousLesEmpruntsAsync()
    {
        var response = await _http.GetAsync("api/emprunts");

        if (!response.IsSuccessStatusCode)
            return new List<EmpruntDto>();

        return await response.Content.ReadFromJsonAsync<List<EmpruntDto>>()
               ?? new List<EmpruntDto>();
    }

    // Enregistrer le retour d'un livre
    public async Task<(bool Success, string Message)> RetournerLivreAsync(
        int empruntId)
    {
        var response = await _http.PostAsync(
            $"api/emprunts/{empruntId}/retour",
            null
        );

        string message = "Une erreur est survenue.";

        try
        {
            var resultat = await response.Content.ReadFromJsonAsync<
                Dictionary<string, JsonElement>>();

            if (resultat != null &&
                resultat.TryGetValue("message", out var valeur))
            {
                message = valeur.GetString() ?? message;
            }
        }
        catch (JsonException)
        {
            // La réponse ne contient pas de JSON exploitable.
        }

        return (response.IsSuccessStatusCode, message);
    }

    // Emprunter un livre
    public async Task<(bool Success, string Message)> EmprunterLivreAsync(
        int livreId)
    {
        var response = await _http.PostAsJsonAsync(
            "api/emprunts",
            new CreateEmpruntDto { LivreId = livreId }
        );

        string message = "Une erreur est survenue.";

        try
        {
            var resultat = await response.Content.ReadFromJsonAsync<
                Dictionary<string, JsonElement>>();

            if (resultat != null &&
                resultat.TryGetValue("message", out var valeur))
            {
                message = valeur.GetString() ?? message;
            }
        }
        catch (JsonException)
        {
            // La réponse ne contient pas de JSON exploitable.
        }

        return (response.IsSuccessStatusCode, message);
    }
}
