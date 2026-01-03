using GestionStages.Data;
using GestionStages.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionStages.Controllers
{
    public class CandidaturesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CandidaturesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: Candidatures/Postuler
        [HttpPost]
        public IActionResult Postuler(int offreStageId)
        {
            var candidature = new Candidature
            {
                OffreStageId = offreStageId,
                EtudiantId = 1, // Étudiant fictif pour la démo
                Statut = "En attente"
            };

            _context.Candidatures.Add(candidature);
            _context.SaveChanges();

            return RedirectToAction("Index", "OffreStages");
        }
    
    public IActionResult Index()
        {
            var candidatures = _context.Candidatures
                .Include(c => c.OffreStage)
                .ToList();

            return View(candidatures);
        }



        public IActionResult Accepter(int id)
        {
            var candidature = _context.Candidatures.Find(id);
            if (candidature == null)
                return NotFound();

            candidature.Statut = "Acceptée";
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Refuser(int id)
        {
            var candidature = _context.Candidatures.Find(id);
            if (candidature == null)
                return NotFound();

            candidature.Statut = "Refusée";
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

    }
}