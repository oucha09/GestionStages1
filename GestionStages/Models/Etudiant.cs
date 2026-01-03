using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace GestionStages.Models
{
    public class Etudiant
    {
        public int Id { get; set; }

        [Required]
        public string Nom { get; set; } = "";

        [Required]
        public string Prenom { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        public string Filiere { get; set; } = "";

        // Lien avec Identity
        public string UserId { get; set; } = "";
        public IdentityUser User { get; set; }
    }
}
