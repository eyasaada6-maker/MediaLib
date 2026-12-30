
using MediaLib.Shared.DTOs.Auth;

namespace MediaLib.Api.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> InscrireAsync(InscriptionDto dto);

    Task<AuthResponseDto> ConnecterAsync(ConnexionDto dto);

    Task<AuthResponseDto> RafraichirAsync(
        RefreshTokenRequestDto dto);

    Task RevoquerRefreshTokenAsync(
        RefreshTokenRequestDto dto);

    // Consulter le profil
    Task<ProfilDto> ObtenirProfilAsync(string userId);

    // Modifier le profil
    Task<ProfilDto> ModifierProfilAsync(
        string userId,
        ModifierProfilDto dto);
}
