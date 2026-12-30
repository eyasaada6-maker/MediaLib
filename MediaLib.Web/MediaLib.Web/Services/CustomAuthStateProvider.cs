
using MediaLib.Shared.DTOs.Auth;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace MediaLib.Web.Services;

public class CustomAuthStateProvider : AuthenticationStateProvider, IDisposable
{
    private ClaimsPrincipal utilisateur =
        new(new ClaimsIdentity());

    private readonly AuthApiService _authApiService;
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private Timer? _timer;

    public string? AccessToken { get; private set; }
    public string? RefreshToken { get; private set; }
    public DateTime? Expiration { get; private set; }

    public string Nom { get; private set; } = "";
    public string Prenom { get; private set; } = "";
    public string Email { get; private set; } = "";

    public bool EstConnecte =>
        utilisateur.Identity?.IsAuthenticated == true;

    public CustomAuthStateProvider(AuthApiService authApiService)
    {
        _authApiService = authApiService;
    }

    public override async Task<AuthenticationState>
        GetAuthenticationStateAsync()
    {
        await VerifierEtRafraichirAsync();

        return new AuthenticationState(utilisateur);
    }

    public void Connecter(AuthResponseDto resultat)
    {
        MettreAJourSession(resultat);
    }

    private void MettreAJourSession(AuthResponseDto resultat)
    {
        AccessToken = resultat.AccessToken;
        RefreshToken = resultat.RefreshToken;
        Expiration = resultat.Expiration;

        Nom = resultat.Nom;
        Prenom = resultat.Prenom;
        Email = resultat.Email;

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, $"{Prenom} {Nom}"),
            new(ClaimTypes.Email, Email)
        };

        foreach (var role in resultat.Roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var identity = new ClaimsIdentity(
            claims,
            authenticationType: "MediaLib");

        utilisateur = new ClaimsPrincipal(identity);

        ProgrammerRenouvellement();

        NotifyAuthenticationStateChanged(
            Task.FromResult(new AuthenticationState(utilisateur)));
    }

    private void ProgrammerRenouvellement()
    {
        _timer?.Dispose();

        if (Expiration == null || RefreshToken == null)
            return;

        // Renouveler une minute avant l'expiration
        var delai = Expiration.Value.ToUniversalTime()
                    - DateTime.UtcNow
                    - TimeSpan.FromMinutes(1);

        if (delai < TimeSpan.Zero)
            delai = TimeSpan.Zero;

        _timer = new Timer(
            async _ => await RenouvelerAutomatiquementAsync(),
            null,
            delai,
            Timeout.InfiniteTimeSpan);
    }

    private async Task RenouvelerAutomatiquementAsync()
    {
        await VerifierEtRafraichirAsync();
    }

    private async Task VerifierEtRafraichirAsync()
    {
        if (!EstConnecte || Expiration == null || RefreshToken == null)
            return;

        await _semaphore.WaitAsync();

        try
        {
            if (!EstConnecte || Expiration == null || RefreshToken == null)
                return;

            // Si le token expire dans moins d'une minute
            if (Expiration.Value.ToUniversalTime()
                > DateTime.UtcNow.AddMinutes(1))
                return;

            var ancienRefreshToken = RefreshToken;

            var (resultat, message) =
                await _authApiService.RafraichirAsync(ancienRefreshToken);

            if (resultat == null)
            {
                Deconnecter();
                return;
            }

            MettreAJourSession(resultat);
        }
        catch
        {
            Deconnecter();
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public void Deconnecter()
    {
        _timer?.Dispose();
        _timer = null;

        AccessToken = null;
        RefreshToken = null;
        Expiration = null;

        Nom = "";
        Prenom = "";
        Email = "";

        utilisateur = new ClaimsPrincipal(
            new ClaimsIdentity());

        NotifyAuthenticationStateChanged(
            Task.FromResult(new AuthenticationState(utilisateur)));
    }

    public void Dispose()
    {
        _timer?.Dispose();
        _semaphore.Dispose();
    }
}
