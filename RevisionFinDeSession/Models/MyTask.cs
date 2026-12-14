using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RevisionFinDeSession.Models
{
    public class MyTask
    {
        public int Id { get; set; }

        //Validations pour le nom de la tâche
        [DisplayName("Name")]
        [Required(ErrorMessage = "RequiredError")]
        [StringLength(64, MinimumLength = 4, ErrorMessage = "StringLengthError")]
        public string Name { get; set; }



        //Validations pour la description de la tâche
        [DisplayName("Comments")]
        [Required(ErrorMessage = "RequiredError")]
        [StringLength(1024, MinimumLength = 10, ErrorMessage = "StringLengthError")]
        public string Comments { get; set; }

        [DisplayName("CompletionDate")]
        public DateTime? CompletionDate { get; set; }

        // RELATION car une tâche appartient à un seul projet, mais un projet peut avoir plusieurs tâches
        //La clé étrangère se trouve du côté plusieurs (N), car plusieurs tâches par projet.
        [DisplayName("Project")]
        public int ProjectId { get; set; }

        [ValidateNever]
        public Project Project { get; set; }
    }
}
