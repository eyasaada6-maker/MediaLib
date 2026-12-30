
using MediaLib.Shared.DTOs.Auth;
using MediaLib.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.RateLimiting;

namespace MediaLib.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // POST: api/auth/inscription
    [EnableRateLimiting("AuthPolicy")]
    [HttpPost("inscription")]
    public async Task<IActionResult> Inscription(
        [FromBody] InscriptionDto dto)
    {
        try
        {
            var result = await _authService.InscrireAsync(dto);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // POST: api/auth/connexion
    [EnableRateLimiting("AuthPolicy")]
    [HttpPost("connexion")]
    public async Task<IActionResult> Connexion(
        [FromBody] ConnexionDto dto)
    {
        try
        {
            var result = await _authService.ConnecterAsync(dto);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    // POST: api/auth/refresh
    [EnableRateLimiting("AuthPolicy")]
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(
        [FromBody] RefreshTokenRequestDto dto)
    {
        try
        {
            var result = await _authService.RafraichirAsync(dto);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    // POST: api/auth/deconnexion
    [HttpPost("deconnexion")]
    public async Task<IActionResult> Deconnexion(
        [FromBody] RefreshTokenRequestDto dto)
    {
        try
        {
            await _authService.RevoquerRefreshTokenAsync(dto);

            return Ok(new
            {
                message = "Déconnexion réussie."
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET: api/auth/moi
    // Consulter le profil de l'utilisateur connecté
    [Authorize]
    [HttpGet("moi")]
    public async Task<IActionResult> Moi()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        try
        {
            var profil = await _authService.ObtenirProfilAsync(userId);
            return Ok(profil);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    // PUT: api/auth/moi
    // Modifier le profil de l'utilisateur connecté
    [Authorize]
    [HttpPut("moi")]
    public async Task<IActionResult> ModifierProfil(
        [FromBody] ModifierProfilDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        try
        {
            var profil = await _authService.ModifierProfilAsync(userId, dto);
            return Ok(profil);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
