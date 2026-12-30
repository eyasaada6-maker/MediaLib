
using MediaLib.Shared.DTOs.Auth;
using System.Net.Http.Headers;


namespace MediaLib.Web.Services;

public class AuthApiService
{
    private readonly HttpClient _http;

    public AuthApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<(bool Success, string Message)> InscrireAsync(
        InscriptionDto dto)
    {
        var response = await _http.PostAsJsonAsync(
            "api/auth/inscription", dto);

        var message = await response.Content.ReadAsStringAsync();

        if (response.IsSuccessStatusCode)
            return (true, "Inscription réussie ! Vous pouvez maintenant vous connecter.");

        return (false, $"Erreur lors de l'inscription. Code HTTP : {(int)response.StatusCode}. {message}");
    }

    public async Task<(AuthResponseDto? Resultat, string Message)> ConnexionAsync(
        ConnexionDto dto)
    {
        var response = await _http.PostAsJsonAsync(
            "api/auth/connexion", dto);

        if (!response.IsSuccessStatusCode)
        {
            var contenu = await response.Content.ReadAsStringAsync();
            return (null, LireMessageErreur(contenu));
        }

        var resultat =
            await response.Content.ReadFromJsonAsync<AuthResponseDto>();

        if (resultat == null)
            return (null, "Réponse invalide du serveur.");

        DefinirAccessToken(resultat.AccessToken);

        return (resultat, string.Empty);
    }

    // Renouveler automatiquement les tokens avec le refresh token
    public async Task<(AuthResponseDto? Resultat, string Message)>
        RafraichirAsync(string refreshToken)
    {
        var response = await _http.PostAsJsonAsync(
            "api/auth/refresh",
            new RefreshTokenRequestDto
            {
                RefreshToken = refreshToken
            });

        if (!response.IsSuccessStatusCode)
        {
            var contenu = await response.Content.ReadAsStringAsync();

            _http.DefaultRequestHeaders.Authorization = null;

            return (null, LireMessageErreur(contenu));
        }

        var resultat =
            await response.Content.ReadFromJsonAsync<AuthResponseDto>();

        if (resultat == null)
        {
            _http.DefaultRequestHeaders.Authorization = null;
            return (null, "Réponse invalide lors du renouvellement du token.");
        }

        DefinirAccessToken(resultat.AccessToken);

        return (resultat, string.Empty);
    }

    private void DefinirAccessToken(string accessToken)
    {
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", accessToken);
    }

    private static string LireMessageErreur(string contenu)
    {
        string message = "Une erreur est survenue.";

        if (string.IsNullOrWhiteSpace(contenu))
            return message;

        try
        {
            using var document =
                System.Text.Json.JsonDocument.Parse(contenu);

            if (document.RootElement.TryGetProperty("message", out var messageElement))
                return messageElement.GetString() ?? message;

            if (document.RootElement.TryGetProperty("title", out var titleElement))
                return titleElement.GetString() ?? message;
        }
        catch (System.Text.Json.JsonException)
        {
            return contenu;
        }

        return message;
    }

    public async Task DeconnexionAsync(string refreshToken)
    {
        try
        {
            await _http.PostAsJsonAsync(
                "api/auth/deconnexion",
                new RefreshTokenRequestDto
                {
                    RefreshToken = refreshToken
                });
        }
        finally
        {
            _http.DefaultRequestHeaders.Authorization = null;
        }
    }

    public async Task<bool> TesterAuthentificationAsync()
    {
        var response = await _http.GetAsync("api/auth/moi");
        return response.IsSuccessStatusCode;
    }

    public async Task<ProfilDto?> ObtenirProfilAsync()
    {
        var response = await _http.GetAsync("api/auth/moi");

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<ProfilDto>();
    }

    public async Task<(bool Success, string Message)> ModifierProfilAsync(
        ModifierProfilDto dto)
    {
        var response = await _http.PutAsJsonAsync("api/auth/moi", dto);

        if (response.IsSuccessStatusCode)
            return (true, "Profil modifié avec succès.");

        var message = await response.Content.ReadAsStringAsync();

        return (false,
            $"Erreur lors de la modification du profil. Code HTTP : {(int)response.StatusCode}. {message}");
    }
}
