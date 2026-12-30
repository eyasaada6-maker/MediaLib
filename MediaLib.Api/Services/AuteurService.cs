
using MediaLib.Api.Data;
using MediaLib.Shared.DTOs.Auteurs;
using MediaLib.Api.Models;
using MediaLib.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Api.Services;

public class AuteurService : IAuteurService
{
    private readonly ApplicationDbContext _context;

    public AuteurService(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Tous les auteurs
    public async Task<List<AuteurDto>> GetAuteursAsync()
    {
        return await _context.Auteurs
            .Select(a => new AuteurDto
            {
                Id = a.Id,
                Nom = a.Nom,
                Prenom = a.Prenom,
                Biographie = a.Biographie
            })
            .ToListAsync();
    }

    // GET: Auteur par ID
    public async Task<AuteurDto?> GetAuteurByIdAsync(int id)
    {
        return await _context.Auteurs
            .Where(a => a.Id == id)
            .Select(a => new AuteurDto
            {
                Id = a.Id,
                Nom = a.Nom,
                Prenom = a.Prenom,
                Biographie = a.Biographie
            })
            .FirstOrDefaultAsync();
    }

    // POST: Créer un auteur
    public async Task<(int? AuteurId, int StatusCode, string Message)>
        CreerAuteurAsync(CreateAuteurDto dto)
    {
        var auteur = new Auteur
        {
            Nom = dto.Nom,
            Prenom = dto.Prenom,
            Biographie = dto.Biographie
        };

        _context.Auteurs.Add(auteur);

        await _context.SaveChangesAsync();

        return (
            auteur.Id,
            201,
            "Auteur créé avec succès."
        );
    }

    // PUT: Modifier un auteur
    public async Task<(int StatusCode, string Message)>
        ModifierAuteurAsync(int id, CreateAuteurDto dto)
    {
        var auteur = await _context.Auteurs.FindAsync(id);

        if (auteur == null)
            return (404, "Auteur introuvable.");

        auteur.Nom = dto.Nom;
        auteur.Prenom = dto.Prenom;
        auteur.Biographie = dto.Biographie;

        await _context.SaveChangesAsync();

        return (200, "Auteur modifié avec succès.");
    }

    // DELETE: Supprimer un auteur
    public async Task<(int StatusCode, string Message)>
        SupprimerAuteurAsync(int id)
    {
        var auteur = await _context.Auteurs
            .FirstOrDefaultAsync(a => a.Id == id);

        if (auteur == null)
            return (404, "Auteur introuvable.");

        // Vérifier si l'auteur est associé à un livre
        var auteurUtilise = await _context.Livres
            .AnyAsync(l => l.AuteurId == id);

        if (auteurUtilise)
        {
            return (
                409,
                "Impossible de supprimer un auteur associé à des livres."
            );
        }

        _context.Auteurs.Remove(auteur);

        await _context.SaveChangesAsync();

        return (200, "Auteur supprimé avec succès.");
    }
}
