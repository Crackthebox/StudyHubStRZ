using System.ComponentModel.DataAnnotations;

namespace StudyHub.Models
{
    public class Post
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Titlul postării este obligatoriu.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "Titlul trebuie să aibă între 3 și 150 de caractere.")]
        [Display(Name = "Titlu")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Materia este obligatorie.")]
        [StringLength(100, ErrorMessage = "Materia poate avea maxim 100 de caractere.")]
        [Display(Name = "Materie")]
        public string Subject { get; set; } = string.Empty;

        [Display(Name = "Conținut text")]
        public string? TextContent { get; set; }

        [Display(Name = "Imagine")]
        public string? ImagePath { get; set; }

        [Display(Name = "Videoclip încărcat")]
        public string? VideoPath { get; set; }

        [Display(Name = "Link YouTube")]
        [Url(ErrorMessage = "Introdu un URL valid.")]
        public string? YoutubeUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<PostReaction> Reactions { get; set; } = new List<PostReaction>();
    }
}