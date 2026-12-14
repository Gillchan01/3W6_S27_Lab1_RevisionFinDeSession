using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;

namespace RevisionFinDeSession.Models
{
    public class Project
    {
        public int Id { get; set; }
        [DisplayName("Name")]
        public string Name { get; set; }

        // RELATION car un projet peut avoir plusieurs tâches, mais une tâche appartient à un seul projet
        [ValidateNever]
        public List<MyTask> MyTasks { get; set; }
    }
}
