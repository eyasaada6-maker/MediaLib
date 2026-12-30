
using MediaLib.Shared.DTOs.Categories;

namespace MediaLib.Api.Services.Interfaces;

public interface ICategorieService
{
    Task<List<CategorieDto>> GetCategoriesAsync();

    Task<CategorieDto?> GetCategorieByIdAsync(int id);

    Task<(int? CategorieId, int StatusCode, string Message)> CreerCategorieAsync(
        CreateCategorieDto dto);

    Task<(int StatusCode, string Message)> ModifierCategorieAsync(
        int id,
        CreateCategorieDto dto);

    Task<(int StatusCode, string Message)> SupprimerCategorieAsync(int id);
}
