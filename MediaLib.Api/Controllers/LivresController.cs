
using MediaLib.Shared.DTOs.Livres;
using MediaLib.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaLib.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LivresController : ControllerBase
{
    private readonly ILivreService _livreService;

    public LivresController(ILivreService livreService)
    {
        _livreService = livreService;
    }

    // GET: api/livres
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetLivres(
        [FromQuery] string? search,
        [FromQuery] int? categorieId,
        [FromQuery] string? sort = "titre",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var (total, livres) = await _livreService.GetLivresAsync(
            search,
            categorieId,
            sort,
            page,
            pageSize
        );

        return Ok(new
        {
            Total = total,
            Page = page,
            PageSize = pageSize,
            Livres = livres
        });
    }

    // GET: api/livres/{id}
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetLivre(int id)
    {
        var livre = await _livreService.GetLivreByIdAsync(id);

        if (livre == null)
            return NotFound(new { message = "Livre introuvable." });

        return Ok(livre);
    }

    // POST: api/livres
    [Authorize(Policy = "PeutGererCatalogue")]
    [HttpPost]
    public async Task<IActionResult> CreateLivre(
        [FromBody] CreateLivreDto dto)
    {
        var result = await _livreService.CreerLivreAsync(dto);

        if (result.StatusCode == 201)
        {
            return CreatedAtAction(
                nameof(GetLivre),
                new { id = result.LivreId },
                new
                {
                    id = result.LivreId,
                    message = result.Message
                }
            );
        }

        return StatusCode(
            result.StatusCode,
            new { message = result.Message }
        );
    }

    // PUT: api/livres/{id}
    [Authorize(Policy = "PeutGererCatalogue")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateLivre(
        int id,
        [FromBody] UpdateLivreDto dto)
    {
        var result = await _livreService.ModifierLivreAsync(id, dto);

        return StatusCode(
            result.StatusCode,
            new { message = result.Message }
        );
    }

    // DELETE: api/livres/{id}
    [Authorize(Policy = "PeutGererCatalogue")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteLivre(int id)
    {
        var result = await _livreService.SupprimerLivreAsync(id);

        return StatusCode(
            result.StatusCode,
            new { message = result.Message }
        );
    }
}
