using MediaLib.Shared.DTOs.Livres;

namespace MediaLib.Api.Services.Interfaces;

public interface ILivreService
{
    Task<(int Total, List<LivreDto> Livres)> GetLivresAsync(
        string? search,
        int? categorieId,
        string? sort,
        int page,
        int pageSize);

    Task<LivreDto?> GetLivreByIdAsync(int id);

    Task<(int? LivreId, int StatusCode, string Message)> CreerLivreAsync(
        CreateLivreDto dto);

    Task<(int StatusCode, string Message)> ModifierLivreAsync(
        int id,
        UpdateLivreDto dto);

    Task<(int StatusCode, string Message)> SupprimerLivreAsync(
        int id);
}