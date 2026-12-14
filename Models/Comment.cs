using System.ComponentModel.DataAnnotations;

namespace StudyHub.Models
{
    public class Comment
    {
        public int Id { get; set; }

        [Required]
        public int PostId { get; set; }
        public Post? Post { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        [Required(ErrorMessage = "Comentariul nu poate fi gol.")]
        [StringLength(1000, ErrorMessage = "Comentariul poate avea maxim 1000 de caractere.")]
        [Display(Name = "Comentariu")]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}