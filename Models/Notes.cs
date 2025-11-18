using Azure;
using System.ComponentModel.DataAnnotations;
namespace BlazorNoteApp.Models
{
    public class Notes
    {

        public Guid Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(25, MinimumLength =2)]
        public string? Title { get; set; }
        [Required(ErrorMessage = "Content is required")]
        public string? Content { get; set; }

        public string? Priority { get; set; }

        public DateTime CreatedDate { get; set; }
        
    }
}
