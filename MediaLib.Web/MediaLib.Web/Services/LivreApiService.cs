
using MediaLib.Shared.DTOs.Livres;
using System.Net.Http.Json;

namespace MediaLib.Web.Services;

public class LivreApiService
{
    private readonly HttpClient _http;

    public LivreApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<LivreDto>> GetLivresAsync()
    {
        var response = await _http.GetFromJsonAsync<LivreListResponse>(
            "api/livres");

        return response?.Livres ?? new List<LivreDto>();
    }

    public async Task<LivreDto?> GetLivreByIdAsync(int id)
    {
        return await _http.GetFromJsonAsync<LivreDto>(
            $"api/livres/{id}");
    }

    public async Task<List<LivreDto>> RechercherLivresAsync(string recherche)
    {
        var url = $"api/livres?search={Uri.EscapeDataString(recherche)}";

        var response = await _http.GetFromJsonAsync<LivreListResponse>(url);

        return response?.Livres ?? new List<LivreDto>();
    }

    public async Task<List<LivreDto>> RechercherEtFiltrerAsync(
        string? recherche,
        int? categorieId,
        string? sort)
    {
        var parametres = new List<string>();

        if (!string.IsNullOrWhiteSpace(recherche))
            parametres.Add($"search={Uri.EscapeDataString(recherche)}");

        if (categorieId.HasValue)
            parametres.Add($"categorieId={categorieId.Value}");

        if (!string.IsNullOrWhiteSpace(sort))
            parametres.Add($"sort={Uri.EscapeDataString(sort)}");

        var url = "api/livres";

        if (parametres.Count > 0)
            url += "?" + string.Join("&", parametres);

        var response = await _http.GetFromJsonAsync<LivreListResponse>(url);

        return response?.Livres ?? new List<LivreDto>();
    }

    public async Task<LivreListResponse?> GetLivresPaginesAsync(
        string? recherche,
        int? categorieId,
        string? sort,
        int page,
        int pageSize)
    {
        var parametres = new List<string>();

        if (!string.IsNullOrWhiteSpace(recherche))
            parametres.Add($"search={Uri.EscapeDataString(recherche)}");

        if (categorieId.HasValue)
            parametres.Add($"categorieId={categorieId.Value}");

        if (!string.IsNullOrWhiteSpace(sort))
            parametres.Add($"sort={Uri.EscapeDataString(sort)}");

        parametres.Add($"page={page}");
        parametres.Add($"pageSize={pageSize}");

        var url = "api/livres?" + string.Join("&", parametres);

        return await _http.GetFromJsonAsync<LivreListResponse>(url);
    }

    // Ajouter un nouveau livre
    public async Task<(bool Success, string Message)> AjouterLivreAsync(
        CreateLivreDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/livres", dto);

        if (response.IsSuccessStatusCode)
            return (true, "Livre ajouté avec succès.");

        return (false,
            $"Erreur lors de l'ajout du livre. Code HTTP : {(int)response.StatusCode}");
    }

    // Modifier un livre existant
    public async Task<(bool Success, string Message)> ModifierLivreAsync(
        int id,
        UpdateLivreDto dto)
    {
        var response = await _http.PutAsJsonAsync(
            $"api/livres/{id}", dto);

        if (response.IsSuccessStatusCode)
            return (true, "Livre modifié avec succès.");

        return (false,
            $"Erreur lors de la modification du livre. Code HTTP : {(int)response.StatusCode}");
    }

    // Supprimer un livre
    public async Task<(bool Success, string Message)> SupprimerLivreAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/livres/{id}");

        if (response.IsSuccessStatusCode)
            return (true, "Livre supprimé avec succès.");

        return (false,
            $"Erreur lors de la suppression du livre. Code HTTP : {(int)response.StatusCode}");
    }
}
