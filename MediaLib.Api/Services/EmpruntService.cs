
using MediaLib.Api.Data;
using MediaLib.Shared.DTOs.Emprunts;
using MediaLib.Api.Models;
using MediaLib.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Api.Services;

public class EmpruntService : IEmpruntService
{
    private readonly ApplicationDbContext _context;

    public EmpruntService(ApplicationDbContext context)
    {
        _context = context;
    }

    // Créer un emprunt
    public async Task<EmpruntDto?> CreerEmpruntAsync(
        int livreId,
        string utilisateurId)
    {
        var livre = await _context.Livres
            .FirstOrDefaultAsync(l => l.Id == livreId);

        if (livre == null)
            return null;

        if (livre.NombreDisponibles <= 0)
            throw new InvalidOperationException(
                "Aucun exemplaire disponible.");

        var empruntsActifs = await _context.Emprunts
            .CountAsync(e =>
                e.UtilisateurId == utilisateurId &&
                e.DateRetourEffective == null);

        if (empruntsActifs >= 5)
            throw new InvalidOperationException(
                "Vous avez atteint la limite de 5 emprunts actifs.");

        var dateEmprunt = DateTime.UtcNow;

        var emprunt = new Emprunt
        {
            LivreId = livre.Id,
            UtilisateurId = utilisateurId,
            DateEmprunt = dateEmprunt,
            DateRetourPrevue = dateEmprunt.AddDays(21)
        };

        livre.NombreDisponibles--;

        _context.Emprunts.Add(emprunt);
        await _context.SaveChangesAsync();

        return new EmpruntDto
        {
            Id = emprunt.Id,
            LivreId = livre.Id,
            LivreTitre = livre.Titre,
            UtilisateurId = utilisateurId,
            UtilisateurEmail = await _context.Users
                .Where(u => u.Id == utilisateurId)
                .Select(u => u.Email ?? "")
                .FirstOrDefaultAsync() ?? "",
            DateEmprunt = emprunt.DateEmprunt,
            DateRetourPrevue = emprunt.DateRetourPrevue,
            DateRetourEffective = null,
            EstEnRetard = false
        };
    }

    // Consulter les emprunts du membre connecté
    public async Task<List<EmpruntDto>> GetMesEmpruntsAsync(
        string utilisateurId)
    {
        return await _context.Emprunts
            .Where(e => e.UtilisateurId == utilisateurId)
            .OrderByDescending(e => e.DateEmprunt)
            .Select(e => new EmpruntDto
            {
                Id = e.Id,
                LivreId = e.LivreId,
                LivreTitre = e.Livre.Titre,
                UtilisateurId = e.UtilisateurId,
                UtilisateurEmail = e.Utilisateur.Email ?? "",
                DateEmprunt = e.DateEmprunt,
                DateRetourPrevue = e.DateRetourPrevue,
                DateRetourEffective = e.DateRetourEffective,
                EstEnRetard =
                    e.DateRetourEffective == null &&
                    e.DateRetourPrevue < DateTime.UtcNow
            })
            .ToListAsync();
    }

    // Consulter tous les emprunts
    public async Task<List<EmpruntDto>> GetTousLesEmpruntsAsync(
        bool? enRetard)
    {
        var query = _context.Emprunts.AsQueryable();

        if (enRetard == true)
        {
            query = query.Where(e =>
                e.DateRetourEffective == null &&
                e.DateRetourPrevue < DateTime.UtcNow);
        }

        return await query
            .OrderByDescending(e => e.DateEmprunt)
            .Select(e => new EmpruntDto
            {
                Id = e.Id,
                LivreId = e.LivreId,
                LivreTitre = e.Livre.Titre,
                UtilisateurId = e.UtilisateurId,
                UtilisateurEmail = e.Utilisateur.Email ?? "",
                DateEmprunt = e.DateEmprunt,
                DateRetourPrevue = e.DateRetourPrevue,
                DateRetourEffective = e.DateRetourEffective,
                EstEnRetard =
                    e.DateRetourEffective == null &&
                    e.DateRetourPrevue < DateTime.UtcNow
            })
            .ToListAsync();
    }

    // Enregistrer le retour d'un livre
    public async Task<bool> RetournerLivreAsync(int empruntId)
    {
        var emprunt = await _context.Emprunts
            .Include(e => e.Livre)
            .FirstOrDefaultAsync(e => e.Id == empruntId);

        if (emprunt == null)
            return false;

        if (emprunt.DateRetourEffective != null)
            throw new InvalidOperationException(
                "Ce livre a déjà été retourné.");

        emprunt.DateRetourEffective = DateTime.UtcNow;
        emprunt.Livre.NombreDisponibles++;

        await _context.SaveChangesAsync();

        return true;
    }

}
