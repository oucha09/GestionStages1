using GestionStages.Data;
using GestionStages.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionStages.Controllers
{
    [Authorize(Roles = "Etudiant")]
    public class ProfilController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ProfilController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // 👉 AFFICHER LE PROFIL
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return NotFound();

            var etudiant = await _context.Etudiants
                .FirstOrDefaultAsync(e => e.UserId == user.Id);

            if (etudiant == null)
                return NotFound();

            return View(etudiant);
        }

        // 👉 ENREGISTRER LES MODIFICATIONS
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Etudiant model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);

            var etudiant = await _context.Etudiants
                .FirstOrDefaultAsync(e => e.UserId == user.Id);

            if (etudiant == null)
                return NotFound();

            etudiant.Nom = model.Nom;
            etudiant.Prenom = model.Prenom;
            etudiant.Filiere = model.Filiere;

            await _context.SaveChangesAsync();

            ViewBag.Message = "Profil mis à jour avec succès ✔";

            return View(etudiant);
        }
    }
}
