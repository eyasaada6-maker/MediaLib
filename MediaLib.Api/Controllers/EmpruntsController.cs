
using System.Security.Claims;
using MediaLib.Shared.DTOs.Emprunts;
using MediaLib.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaLib.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmpruntsController : ControllerBase
{
    private readonly IEmpruntService _empruntService;

    public EmpruntsController(IEmpruntService empruntService)
    {
        _empruntService = empruntService;
    }

    // POST: api/emprunts
    // Un membre emprunte un livre
    [HttpPost]
    [Authorize(Policy = "PeutEmprunter")]
    public async Task<IActionResult> CreateEmprunt(
        [FromBody] CreateEmpruntDto dto)
    {
        var utilisateurId =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (utilisateurId == null)
            return Unauthorized();

        try
        {
            var emprunt = await _empruntService.CreerEmpruntAsync(
                dto.LivreId,
                utilisateurId);

            if (emprunt == null)
                return NotFound(new
                {
                    message = "Livre introuvable."
                });

            return Ok(new
            {
                message = "Emprunt enregistré avec succès.",
                empruntId = emprunt.Id,
                dateRetourPrevue = emprunt.DateRetourPrevue
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET: api/emprunts/moi
    // Un membre consulte ses propres emprunts
    [HttpGet("moi")]
    [Authorize(Policy = "PeutEmprunter")]
    public async Task<IActionResult> GetMesEmprunts()
    {
        var utilisateurId =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (utilisateurId == null)
            return Unauthorized();

        var emprunts = await _empruntService.GetMesEmpruntsAsync(
            utilisateurId);

        return Ok(emprunts);
    }

    // GET: api/emprunts
    // Bibliothécaire et Admin consultent tous les emprunts
    [HttpGet]
    [Authorize(Policy = "PeutGererCatalogue")]
    public async Task<IActionResult> GetAllEmprunts(
        [FromQuery] bool? enRetard)
    {
        var emprunts =
            await _empruntService.GetTousLesEmpruntsAsync(enRetard);

        return Ok(emprunts);
    }

    // POST: api/emprunts/5/retour
    // Bibliothécaire ou Admin enregistre un retour
    [HttpPost("{id:int}/retour")]
    [Authorize(Policy = "PeutGererCatalogue")]
    public async Task<IActionResult> RetournerLivre(int id)
    {
        try
        {
            var resultat =
                await _empruntService.RetournerLivreAsync(id);

            if (!resultat)
                return NotFound(new
                {
                    message = "Emprunt introuvable."
                });

            return Ok(new
            {
                message = "Retour enregistré avec succès."
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
