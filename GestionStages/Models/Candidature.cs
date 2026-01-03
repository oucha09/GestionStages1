using System;
using System.ComponentModel.DataAnnotations;

namespace GestionStages.Models
{
    public class Candidature
    {
        public int Id { get; set; }

        public int EtudiantId { get; set; }
        public Etudiant Etudiant { get; set; }

        public int OffreStageId { get; set; }
        public OffreStage OffreStage { get; set; }

        public DateTime DateCandidature { get; set; } = DateTime.Now;

        public string Statut { get; set; } = "En attente";
    }
}
