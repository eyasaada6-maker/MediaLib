
using MediaLib.Shared.DTOs.Categories;
using System.Net.Http.Json;

namespace MediaLib.Web.Services;

public class CategorieApiService
{
    private readonly HttpClient _http;

    public CategorieApiService(HttpClient http)
    {
        _http = http;
    }

    // Récupérer toutes les catégories
    public async Task<List<CategorieDto>> GetCategoriesAsync()
    {
        return await _http.GetFromJsonAsync<List<CategorieDto>>(
            "api/categories") ?? new List<CategorieDto>();
    }

    // Ajouter une nouvelle catégorie
    public async Task<(bool Success, string Message)> AjouterCategorieAsync(
        CreateCategorieDto dto)
    {
        var response = await _http.PostAsJsonAsync(
            "api/categories", dto);

        if (response.IsSuccessStatusCode)
            return (true, "Catégorie ajoutée avec succès.");

        return (false,
            $"Erreur lors de l'ajout de la catégorie. Code HTTP : {(int)response.StatusCode}");
    }

    // Modifier une catégorie existante
    public async Task<(bool Success, string Message)> ModifierCategorieAsync(
        int id,
        UpdateCategorieDto dto)
    {
        var response = await _http.PutAsJsonAsync(
            $"api/categories/{id}", dto);

        if (response.IsSuccessStatusCode)
            return (true, "Catégorie modifiée avec succès.");

        return (false,
            $"Erreur lors de la modification de la catégorie. Code HTTP : {(int)response.StatusCode}");
    }

    // Supprimer une catégorie
    public async Task<(bool Success, string Message)> SupprimerCategorieAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/categories/{id}");

        if (response.IsSuccessStatusCode)
            return (true, "Catégorie supprimée avec succès.");

        return (false,
            $"Erreur lors de la suppression de la catégorie. Code HTTP : {(int)response.StatusCode}");
    }
}
