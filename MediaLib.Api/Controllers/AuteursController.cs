
using MediaLib.Shared.DTOs.Auteurs;
using MediaLib.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaLib.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AuteursController : ControllerBase
{
    private readonly IAuteurService _auteurService;

    public AuteursController(IAuteurService auteurService)
    {
        _auteurService = auteurService;
    }

    // GET: api/auteurs
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetAuteurs()
    {
        var auteurs = await _auteurService.GetAuteursAsync();

        return Ok(auteurs);
    }

    // GET: api/auteurs/5
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAuteur(int id)
    {
        var auteur = await _auteurService.GetAuteurByIdAsync(id);

        if (auteur == null)
            return NotFound(new { message = "Auteur introuvable." });

        return Ok(auteur);
    }

    // POST: api/auteurs
    [Authorize(Policy = "PeutGererCatalogue")]
    [HttpPost]
    public async Task<IActionResult> CreateAuteur(
        [FromBody] CreateAuteurDto dto)
    {
        var result = await _auteurService.CreerAuteurAsync(dto);

        return CreatedAtAction(
            nameof(GetAuteur),
            new { id = result.AuteurId },
            new
            {
                id = result.AuteurId,
                message = result.Message
            }
        );
    }

    // PUT: api/auteurs/5
    [Authorize(Policy = "PeutGererCatalogue")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAuteur(
        int id,
        [FromBody] CreateAuteurDto dto)
    {
        var result = await _auteurService.ModifierAuteurAsync(id, dto);

        return StatusCode(
            result.StatusCode,
            new { message = result.Message }
        );
    }

    // DELETE: api/auteurs/5
    [Authorize(Policy = "PeutGererCatalogue")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAuteur(int id)
    {
        var result = await _auteurService.SupprimerAuteurAsync(id);

        return StatusCode(
            result.StatusCode,
            new { message = result.Message }
        );
    }
}
