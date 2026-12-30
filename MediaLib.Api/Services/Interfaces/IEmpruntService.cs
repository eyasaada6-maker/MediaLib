using MediaLib.Shared.DTOs.Emprunts;

namespace MediaLib.Api.Services.Interfaces;

public interface IEmpruntService
{
    Task<EmpruntDto?> CreerEmpruntAsync(
        int livreId,
        string utilisateurId);

    Task<List<EmpruntDto>> GetMesEmpruntsAsync(
        string utilisateurId);

    Task<List<EmpruntDto>> GetTousLesEmpruntsAsync(
        bool? enRetard);

    Task<bool> RetournerLivreAsync(int empruntId);
}