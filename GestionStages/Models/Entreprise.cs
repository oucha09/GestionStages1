using System.ComponentModel.DataAnnotations;

namespace GestionStages.Models
{
    public class Entreprise
    {
        public int Id { get; set; }

        [Required]
        public string Nom { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }
    }
}
