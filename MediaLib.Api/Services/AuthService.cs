
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using MediaLib.Api.Data;
using MediaLib.Shared.DTOs.Auth;
using MediaLib.Api.Models;
using MediaLib.Api.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace MediaLib.Api.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<Utilisateur> _userManager;
    private readonly SignInManager<Utilisateur> _signInManager;
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(
        UserManager<Utilisateur> userManager,
        SignInManager<Utilisateur> signInManager,
        ApplicationDbContext context,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
        _configuration = configuration;
    }

    // REGISTER
    public async Task<AuthResponseDto> InscrireAsync(
        InscriptionDto dto)
    {
        var existingUser =
            await _userManager.FindByEmailAsync(dto.Email);

        if (existingUser != null)
        {
            throw new InvalidOperationException(
                "Cet email est déjà utilisé.");
        }

        var user = new Utilisateur
        {
            UserName = dto.Email,
            Email = dto.Email,
            Nom = dto.Nom,
            Prenom = dto.Prenom,
            DateInscription = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(
            user, dto.MotDePasse);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(", ",
                    result.Errors.Select(e => e.Description)));
        }

        var roleResult = await _userManager.AddToRoleAsync(
            user, "Membre");

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            throw new InvalidOperationException(
                string.Join(", ",
                    roleResult.Errors.Select(e => e.Description)));
        }

        return await GenerateTokenAsync(user);
    }

    // LOGIN
    public async Task<AuthResponseDto> ConnecterAsync(
        ConnexionDto dto)
    {
        var user =
            await _userManager.FindByEmailAsync(dto.Email);

        if (user == null)
        {
            throw new InvalidOperationException(
                "Email ou mot de passe incorrect.");
        }

        var result =
            await _signInManager.CheckPasswordSignInAsync(
                user,
                dto.MotDePasse,
                lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            throw new InvalidOperationException(
                "Votre compte est temporairement verrouillé après plusieurs tentatives échouées.");
        }

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                "Email ou mot de passe incorrect.");
        }

        return await GenerateTokenAsync(user);
    }

    // REFRESH ACCESS TOKEN
    public async Task<AuthResponseDto> RafraichirAsync(
        RefreshTokenRequestDto dto)
    {
        var tokenHash = HashToken(dto.RefreshToken);

        var storedToken = await _context.RefreshTokens
            .Include(rt => rt.Utilisateur)
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);

        if (storedToken == null ||
            storedToken.EstRevoque ||
            storedToken.DateExpiration <= DateTime.UtcNow)
        {
            throw new InvalidOperationException(
                "Refresh token invalide ou expiré.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        storedToken.DateRevocation = DateTime.UtcNow;

        var response = await GenerateTokenAsync(
            storedToken.Utilisateur);

        await transaction.CommitAsync();

        return response;
    }

    // LOGOUT / REVOKE REFRESH TOKEN
    public async Task RevoquerRefreshTokenAsync(
        RefreshTokenRequestDto dto)
    {
        var tokenHash = HashToken(dto.RefreshToken);

        var storedToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);

        if (storedToken == null)
        {
            throw new InvalidOperationException(
                "Refresh token introuvable.");
        }

        if (!storedToken.EstRevoque)
        {
            storedToken.DateRevocation = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }
    }

    // GET PROFILE
    public async Task<ProfilDto> ObtenirProfilAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
        {
            throw new InvalidOperationException(
                "Utilisateur introuvable.");
        }

        var roles = await _userManager.GetRolesAsync(user);

        return new ProfilDto
        {
            Id = user.Id,
            Nom = user.Nom,
            Prenom = user.Prenom,
            Email = user.Email ?? "",
            DateInscription = user.DateInscription,
            Roles = roles.ToList()
        };
    }

    // UPDATE PROFILE
    public async Task<ProfilDto> ModifierProfilAsync(
        string userId,
        ModifierProfilDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
        {
            throw new InvalidOperationException(
                "Utilisateur introuvable.");
        }

        // Vérifier si l'email est déjà utilisé
        var existingUser =
            await _userManager.FindByEmailAsync(dto.Email);

        if (existingUser != null && existingUser.Id != userId)
        {
            throw new InvalidOperationException(
                "Cette adresse email est déjà utilisée.");
        }

        // Mettre à jour les informations
        user.Nom = dto.Nom;
        user.Prenom = dto.Prenom;
        user.Email = dto.Email;
        user.UserName = dto.Email;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(", ",
                    result.Errors.Select(e => e.Description)));
        }

        var roles = await _userManager.GetRolesAsync(user);

        return new ProfilDto
        {
            Id = user.Id,
            Nom = user.Nom,
            Prenom = user.Prenom,
            Email = user.Email ?? "",
            DateInscription = user.DateInscription,
            Roles = roles.ToList()
        };
    }

    // GENERATE JWT + REFRESH TOKEN
    private async Task<AuthResponseDto> GenerateTokenAsync(
        Utilisateur user)
    {
        var jwtSettings =
            _configuration.GetSection("Jwt");

        var secretKey = jwtSettings["SecretKey"]
            ?? throw new InvalidOperationException(
                "JWT SecretKey manquante.");

        var issuer = jwtSettings["Issuer"]
            ?? throw new InvalidOperationException(
                "JWT Issuer manquant.");

        var audience = jwtSettings["Audience"]
            ?? throw new InvalidOperationException(
                "JWT Audience manquant.");

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secretKey));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var roles = await _userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                user.Id),

            new Claim(
                ClaimTypes.Name,
                user.UserName ?? ""),

            new Claim(
                ClaimTypes.Email,
                user.Email ?? "")
        };

        claims.AddRange(
            roles.Select(role =>
                new Claim(ClaimTypes.Role, role)));

        var expiration = DateTime.UtcNow.AddMinutes(15);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiration,
            signingCredentials: credentials);

        // Generate a secure random refresh token
        var refreshToken = GenerateRefreshToken();

        // Store only its SHA-256 hash in the database
        var refreshTokenEntity = new RefreshToken
        {
            TokenHash = HashToken(refreshToken),
            UtilisateurId = user.Id,
            DateCreation = DateTime.UtcNow,
            DateExpiration = DateTime.UtcNow.AddDays(7)
        };

        _context.RefreshTokens.Add(refreshTokenEntity);

        await _context.SaveChangesAsync();

        return new AuthResponseDto
        {
            AccessToken = new JwtSecurityTokenHandler()
                .WriteToken(token),

            RefreshToken = refreshToken,

            Expiration = expiration,
            Email = user.Email ?? "",

            // Added: member's identity
            Nom = user.Nom,
            Prenom = user.Prenom,

            Roles = roles
        };
    }

    // GENERATE RANDOM REFRESH TOKEN
    private static string GenerateRefreshToken()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(64);

        return Convert.ToBase64String(randomBytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');
    }

    // HASH REFRESH TOKEN
    private static string HashToken(string token)
    {
        var bytes = Encoding.UTF8.GetBytes(token);
        var hash = SHA256.HashData(bytes);

        return Convert.ToHexString(hash);
    }
}
