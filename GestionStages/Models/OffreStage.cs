using System.ComponentModel.DataAnnotations;

namespace GestionStages.Models
{
    public class OffreStage
    {
        public int Id { get; set; }

        [Required]
        public string Titre { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int? EntrepriseId { get; set; }

        public Entreprise? Entreprise { get; set; } // ✅ CORRECTION ICI
    }
}
