using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;

namespace RevisionFinDeSession.Models
{
    public class Project
    {
        public int Id { get; set; }
        [DisplayName("Name")]
        public string Name { get; set; }

<<<<<<< Updated upstream
        public List<MyTask>? MyTasks { get; set; }
=======
        public virtual List<MyTask>? Tasks { get; set; }
>>>>>>> Stashed changes
    }
}
