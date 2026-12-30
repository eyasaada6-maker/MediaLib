
using MediaLib.Shared.DTOs.Auteurs;

namespace MediaLib.Api.Services.Interfaces;

public interface IAuteurService
{
    Task<List<AuteurDto>> GetAuteursAsync();

    Task<AuteurDto?> GetAuteurByIdAsync(int id);

    Task<(int? AuteurId, int StatusCode, string Message)> CreerAuteurAsync(
        CreateAuteurDto dto);

    Task<(int StatusCode, string Message)> ModifierAuteurAsync(
        int id,
        CreateAuteurDto dto);

    Task<(int StatusCode, string Message)> SupprimerAuteurAsync(int id);
}
