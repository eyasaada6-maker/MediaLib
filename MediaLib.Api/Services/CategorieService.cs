
using MediaLib.Api.Data;
using MediaLib.Shared.DTOs.Categories;
using MediaLib.Api.Models;
using MediaLib.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Api.Services;

public class CategorieService : ICategorieService
{
    private readonly ApplicationDbContext _context;

    public CategorieService(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Toutes les catégories
    public async Task<List<CategorieDto>> GetCategoriesAsync()
    {
        return await _context.Categories
            .OrderBy(c => c.Libelle)
            .Select(c => new CategorieDto
            {
                Id = c.Id,
                Libelle = c.Libelle
            })
            .ToListAsync();
    }

    // GET: Catégorie par ID
    public async Task<CategorieDto?> GetCategorieByIdAsync(int id)
    {
        return await _context.Categories
            .Where(c => c.Id == id)
            .Select(c => new CategorieDto
            {
                Id = c.Id,
                Libelle = c.Libelle
            })
            .FirstOrDefaultAsync();
    }

    // POST: Créer une catégorie
    public async Task<(int? CategorieId, int StatusCode, string Message)>
        CreerCategorieAsync(CreateCategorieDto dto)
    {
        var categorie = new Categorie
        {
            Libelle = dto.Libelle
        };

        _context.Categories.Add(categorie);
        await _context.SaveChangesAsync();

        return (
            categorie.Id,
            201,
            "Catégorie créée avec succès."
        );
    }

    // PUT: Modifier une catégorie
    public async Task<(int StatusCode, string Message)>
        ModifierCategorieAsync(int id, CreateCategorieDto dto)
    {
        var categorie = await _context.Categories.FindAsync(id);

        if (categorie == null)
            return (404, "Catégorie introuvable.");

        categorie.Libelle = dto.Libelle;

        await _context.SaveChangesAsync();

        return (200, "Catégorie modifiée avec succès.");
    }

    // DELETE: Supprimer une catégorie
    public async Task<(int StatusCode, string Message)>
        SupprimerCategorieAsync(int id)
    {
        var categorie = await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == id);

        if (categorie == null)
            return (404, "Catégorie introuvable.");

        // Vérifier si la catégorie est associée à un livre
        var categorieUtilisee = await _context.Livres
            .AnyAsync(l => l.CategorieId == id);

        if (categorieUtilisee)
        {
            return (
                409,
                "Impossible de supprimer une catégorie associée à des livres."
            );
        }

        _context.Categories.Remove(categorie);
        await _context.SaveChangesAsync();

        return (200, "Catégorie supprimée avec succès.");
    }
}
