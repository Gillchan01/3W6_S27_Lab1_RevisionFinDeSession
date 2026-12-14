using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RevisionFinDeSession.Models
{
    public class MyTask
    {
        public int Id { get; set; }

        //Validations pour le nom de la tâche
        [Required]
        [StringLength(64, MinimumLength = 4)]
        public string Name { get; set; }
        //Validations pour la description de la tâche
        [Required]
        [StringLength(1024, MinimumLength = 10)]
        public string Comments { get; set; }
        public DateTime? CompletionDate { get; set; }

        // RELATION car une tâche appartient à un seul projet, mais un projet peut avoir plusieurs tâches
        //La clé étrangère se trouve du côté plusieurs (N), car plusieurs tâches par projet.
        public int ProjectId { get; set; }

        [ValidateNever]
        public Project Project { get; set; }
    }
}
