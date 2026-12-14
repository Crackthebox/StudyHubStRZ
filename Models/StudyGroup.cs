using System.ComponentModel.DataAnnotations;

namespace StudyHub.Models
{
    public class StudyGroup
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Denumirea grupului este obligatorie.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Denumirea trebuie să aibă între 3 și 100 de caractere.")]
        [Display(Name = "Denumire grup")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Descrierea grupului este obligatorie.")]
        [StringLength(1000, ErrorMessage = "Descrierea poate avea maxim 1000 de caractere.")]
        [Display(Name = "Descriere")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Materia este obligatorie.")]
        [StringLength(100, ErrorMessage = "Numele materiei poate avea maxim 100 de caractere.")]
        [Display(Name = "Materie")]
        public string Subject { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public string ModeratorId { get; set; } = string.Empty;
        public ApplicationUser? Moderator { get; set; }

        public ICollection<GroupMember> Members { get; set; } = new List<GroupMember>();
        public ICollection<GroupMessage> Messages { get; set; } = new List<GroupMessage>();
    }
}