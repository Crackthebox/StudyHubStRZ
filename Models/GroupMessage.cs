using System.ComponentModel.DataAnnotations;

namespace StudyHub.Models
{
    public class GroupMessage
    {
        public int Id { get; set; }

        [Required]
        public int StudyGroupId { get; set; }
        public StudyGroup? StudyGroup { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        [Required(ErrorMessage = "Mesajul nu poate fi gol.")]
        [StringLength(2000, ErrorMessage = "Mesajul poate avea maxim 2000 de caractere.")]
        [Display(Name = "Mesaj")]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}