
using MediaLib.Shared.DTOs.Categories;
using MediaLib.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaLib.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoriesController : ControllerBase
{
    private readonly ICategorieService _categorieService;

    public CategoriesController(ICategorieService categorieService)
    {
        _categorieService = categorieService;
    }

    // GET: api/categories
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _categorieService.GetCategoriesAsync();

        return Ok(categories);
    }

    // GET: api/categories/5
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetCategorie(int id)
    {
        var categorie = await _categorieService.GetCategorieByIdAsync(id);

        if (categorie == null)
            return NotFound(new { message = "Catégorie introuvable." });

        return Ok(categorie);
    }

    // POST: api/categories
    [Authorize(Policy = "PeutGererCatalogue")]
    [HttpPost]
    public async Task<IActionResult> CreateCategorie(
        [FromBody] CreateCategorieDto dto)
    {
        var result = await _categorieService.CreerCategorieAsync(dto);

        return CreatedAtAction(
            nameof(GetCategorie),
            new { id = result.CategorieId },
            new
            {
                id = result.CategorieId,
                message = result.Message
            }
        );
    }

    // PUT: api/categories/5
    [Authorize(Policy = "PeutGererCatalogue")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateCategorie(
        int id,
        [FromBody] CreateCategorieDto dto)
    {
        var result = await _categorieService.ModifierCategorieAsync(id, dto);

        return StatusCode(
            result.StatusCode,
            new { message = result.Message }
        );
    }

    // DELETE: api/categories/5
    [Authorize(Policy = "PeutGererCatalogue")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCategorie(int id)
    {
        var result = await _categorieService.SupprimerCategorieAsync(id);

        return StatusCode(
            result.StatusCode,
            new { message = result.Message }
        );
    }
}
