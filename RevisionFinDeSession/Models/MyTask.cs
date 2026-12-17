using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RevisionFinDeSession.Models
{
    public class MyTask
    {
        public int Id { get; set; }

<<<<<<< Updated upstream
        [Required]
        [StringLength(64, MinimumLength = 4)]
        public string Name { get; set; }

        [StringLength(1024, MinimumLength = 10)]
        public string? Comments { get; set; }
        public DateTime? CompletionDate { get; set; }
        public int ProjectId { get; set; }

        [ValidateNever]
        public Project? Project { get; set; }
=======
        [Display(Name = "Name")]
        [Required(ErrorMessage = "RequiredField")]
        [StringLength(64, MinimumLength = 4, ErrorMessage = "StringLengthRange")]
        public string Name { get; set; }

        [Display(Name = "Comments")]
        [Required(ErrorMessage = "RequiredField")]
        [StringLength(1024, MinimumLength = 10, ErrorMessage = "StringLengthRange")]
        public string Comments { get; set; }

        public DateTime? CompletionDate { get; set; }

        [Display(Name = "Project")]
        public int ProjectId { get; set; }

        [ValidateNever]
        public virtual Project? Project { get; set; }
>>>>>>> Stashed changes
    }
}