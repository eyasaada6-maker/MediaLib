
using MediaLib.Api.Data;
using MediaLib.Shared.DTOs.Livres;
using MediaLib.Api.Models;
using MediaLib.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Api.Services;

public class LivreService : ILivreService
{
    private readonly ApplicationDbContext _context;

    public LivreService(ApplicationDbContext context)
    {
        _context = context;
    }

    // Consulter, rechercher, filtrer et trier les livres
    public async Task<(int Total, List<LivreDto> Livres)> GetLivresAsync(
        string? search,
        int? categorieId,
        string? sort,
        int page,
        int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var query = _context.Livres
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(l =>
                l.Titre.Contains(search) ||
                l.Auteur.Nom.Contains(search) ||
                l.Auteur.Prenom.Contains(search));
        }

        if (categorieId.HasValue)
        {
            query = query.Where(l =>
                l.CategorieId == categorieId.Value);
        }

        query = sort?.ToLower() switch
        {
            "annee" => query.OrderByDescending(
                l => l.AnneePublication),

            "titre-desc" => query.OrderByDescending(
                l => l.Titre),

            "recent" => query
    .OrderByDescending(l => l.DateAjout)
    .ThenByDescending(l => l.Id),

            _ => query.OrderBy(l => l.Titre)
        };

        var total = await query.CountAsync();

        var livres = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new LivreDto
            {
                Id = l.Id,
                DateAjout = l.DateAjout,
                Titre = l.Titre,
                ISBN = l.ISBN,
                Resume = l.Resume,
                AnneePublication = l.AnneePublication,
                NombreExemplaires = l.NombreExemplaires,
                NombreDisponibles = l.NombreDisponibles,
                CouvertureUrl = l.CouvertureUrl,
                AuteurId = l.AuteurId,
                AuteurNom = l.Auteur.Prenom + " " + l.Auteur.Nom,
                CategorieId = l.CategorieId,
                CategorieLibelle = l.Categorie.Libelle
            })
            .ToListAsync();

        return (total, livres);
    }

    // Consulter un livre par ID
    public async Task<LivreDto?> GetLivreByIdAsync(int id)
    {
        return await _context.Livres
            .Where(l => l.Id == id)
            .Select(l => new LivreDto
            {
                Id = l.Id,
                DateAjout = l.DateAjout,
                Titre = l.Titre,
                ISBN = l.ISBN,
                Resume = l.Resume,
                AnneePublication = l.AnneePublication,
                NombreExemplaires = l.NombreExemplaires,
                NombreDisponibles = l.NombreDisponibles,
                CouvertureUrl = l.CouvertureUrl,
                AuteurId = l.AuteurId,
                AuteurNom = l.Auteur.Prenom + " " + l.Auteur.Nom,
                CategorieId = l.CategorieId,
                CategorieLibelle = l.Categorie.Libelle
            })
            .FirstOrDefaultAsync();
    }

    // Ajouter un livre
    public async Task<(int? LivreId, int StatusCode, string Message)>
        CreerLivreAsync(CreateLivreDto dto)
    {
        if (await _context.Livres.AnyAsync(
            l => l.ISBN == dto.ISBN))
        {
            return (null, 409, "Cet ISBN existe déjà.");
        }

        var auteurExists = await _context.Auteurs
            .AnyAsync(a => a.Id == dto.AuteurId);

        var categorieExists = await _context.Categories
            .AnyAsync(c => c.Id == dto.CategorieId);

        if (!auteurExists || !categorieExists)
        {
            return (
                null,
                400,
                "Auteur ou catégorie introuvable."
            );
        }

        var livre = new Livre
        {
            Titre = dto.Titre,
            ISBN = dto.ISBN,
            Resume = dto.Resume,
            AnneePublication = dto.AnneePublication,
            NombreExemplaires = dto.NombreExemplaires,
            NombreDisponibles = dto.NombreExemplaires,
            CouvertureUrl = dto.CouvertureUrl,
            AuteurId = dto.AuteurId,
            CategorieId = dto.CategorieId
        };

        _context.Livres.Add(livre);
        await _context.SaveChangesAsync();

        return (
            livre.Id,
            201,
            "Livre créé avec succès."
        );
    }

    // Modifier un livre
    public async Task<(int StatusCode, string Message)>
        ModifierLivreAsync(int id, UpdateLivreDto dto)
    {
        var livre = await _context.Livres.FindAsync(id);

        if (livre == null)
        {
            return (404, "Livre introuvable.");
        }

        if (await _context.Livres.AnyAsync(
            l => l.ISBN == dto.ISBN && l.Id != id))
        {
            return (409, "Cet ISBN existe déjà.");
        }

        var auteurExists = await _context.Auteurs
            .AnyAsync(a => a.Id == dto.AuteurId);

        var categorieExists = await _context.Categories
            .AnyAsync(c => c.Id == dto.CategorieId);

        if (!auteurExists || !categorieExists)
        {
            return (400, "Auteur ou catégorie introuvable.");
        }

        var exemplairesEmpruntes =
            livre.NombreExemplaires - livre.NombreDisponibles;

        if (dto.NombreExemplaires < exemplairesEmpruntes)
        {
            return (
                400,
                "Impossible de réduire le stock sous le nombre d'exemplaires empruntés."
            );
        }

        livre.Titre = dto.Titre;
        livre.ISBN = dto.ISBN;
        livre.Resume = dto.Resume;
        livre.AnneePublication = dto.AnneePublication;
        livre.NombreExemplaires = dto.NombreExemplaires;

        livre.NombreDisponibles =
            dto.NombreExemplaires - exemplairesEmpruntes;

        livre.CouvertureUrl = dto.CouvertureUrl;
        livre.AuteurId = dto.AuteurId;
        livre.CategorieId = dto.CategorieId;

        await _context.SaveChangesAsync();

        return (200, "Livre modifié avec succès.");
    }

    // Supprimer un livre
    public async Task<(int StatusCode, string Message)>
        SupprimerLivreAsync(int id)
    {
        var livre = await _context.Livres
            .Include(l => l.Emprunts)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (livre == null)
        {
            return (404, "Livre introuvable.");
        }

        if (livre.Emprunts.Any())
        {
            return (
                409,
                "Impossible de supprimer un livre ayant un historique d'emprunts."
            );
        }

        _context.Livres.Remove(livre);
        await _context.SaveChangesAsync();

        return (200, "Livre supprimé avec succès.");
    }
}
