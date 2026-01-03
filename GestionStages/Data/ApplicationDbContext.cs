using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GestionStages.Models;

namespace GestionStages.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Etudiant> Etudiants { get; set; }
        public DbSet<Entreprise> Entreprises { get; set; }
        public DbSet<OffreStage> OffresStages { get; set; }
        public DbSet<Candidature> Candidatures { get; set; }
    }
}
