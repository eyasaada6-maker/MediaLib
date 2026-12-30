
using MediaLib.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "EstAdmin")]
public class AdminController : ControllerBase
{
    private readonly UserManager<Utilisateur> _userManager;

    public AdminController(UserManager<Utilisateur> userManager)
    {
        _userManager = userManager;
    }

    // GET: api/admin/utilisateurs
    // Consulter tous les utilisateurs
    [HttpGet("utilisateurs")]
    public async Task<IActionResult> GetUtilisateurs()
    {
        var utilisateurs = await _userManager.Users
            .Select(u => new
            {
                u.Id,
                u.Nom,
                u.Prenom,
                u.Email,
                u.DateInscription,
                u.LockoutEnabled,
                u.LockoutEnd
            })
            .ToListAsync();

        var resultat = new List<object>();

        foreach (var utilisateur in utilisateurs)
        {
            var user = await _userManager.FindByIdAsync(utilisateur.Id);
            var roles = user == null
                ? new List<string>()
                : (await _userManager.GetRolesAsync(user)).ToList();

            resultat.Add(new
            {
                utilisateur.Id,
                utilisateur.Nom,
                utilisateur.Prenom,
                utilisateur.Email,
                utilisateur.DateInscription,
                Roles = roles,
                EstDesactive = utilisateur.LockoutEnd.HasValue &&
                               utilisateur.LockoutEnd.Value > DateTimeOffset.UtcNow
            });
        }

        return Ok(resultat);
    }

    // PUT: api/admin/utilisateurs/{id}/desactiver
    // Désactiver un compte
    [HttpPut("utilisateurs/{id}/desactiver")]
    public async Task<IActionResult> DesactiverUtilisateur(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return NotFound(new { message = "Utilisateur introuvable." });

        if (await _userManager.IsInRoleAsync(user, "Admin"))
            return BadRequest(new { message = "Impossible de désactiver un administrateur." });

        user.LockoutEnabled = true;
        user.LockoutEnd = DateTimeOffset.MaxValue;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
            return BadRequest(new { message = "Impossible de désactiver ce compte." });

        return Ok(new { message = "Compte désactivé avec succès." });
    }

    // PUT: api/admin/utilisateurs/{id}/activer
    // Réactiver un compte
    [HttpPut("utilisateurs/{id}/activer")]
    public async Task<IActionResult> ActiverUtilisateur(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return NotFound(new { message = "Utilisateur introuvable." });

        user.LockoutEnd = null;
        user.AccessFailedCount = 0;
        user.LockoutEnabled = true;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                message = string.Join(", ",
                    result.Errors.Select(e => e.Description))
            });
        }

        return Ok(new
        {
            message = "Compte réactivé avec succès."
        });
    }

    // PUT: api/admin/utilisateurs/{id}/role
    // Modifier le rôle d'un utilisateur
    [HttpPut("utilisateurs/{id}/role")]
    public async Task<IActionResult> ModifierRole(
        string id,
        [FromBody] ModifierRoleRequest request)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return NotFound(new { message = "Utilisateur introuvable." });

        var rolesAutorises = new[] { "Membre", "Bibliothecaire", "Admin" };

        if (!rolesAutorises.Contains(request.Role))
            return BadRequest(new { message = "Rôle invalide." });

        if (await _userManager.IsInRoleAsync(user, "Admin"))
            return BadRequest(new { message = "La modification du rôle d'un administrateur n'est pas autorisée." });

        var anciensRoles = await _userManager.GetRolesAsync(user);

        var suppression = await _userManager.RemoveFromRolesAsync(user, anciensRoles);

        if (!suppression.Succeeded)
            return BadRequest(new { message = "Impossible de supprimer les anciens rôles." });

        var ajout = await _userManager.AddToRoleAsync(user, request.Role);

        if (!ajout.Succeeded)
            return BadRequest(new { message = "Impossible d'attribuer le nouveau rôle." });

        return Ok(new { message = "Rôle modifié avec succès." });
    }
}

public class ModifierRoleRequest
{
    public string Role { get; set; } = string.Empty;
}
