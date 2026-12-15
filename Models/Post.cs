using System.ComponentModel.DataAnnotations;

namespace StudyHub.Models;

public class Post
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Titlul este obligatoriu.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "Titlul trebuie să aibă între 3 și 150 de caractere.")]
    [Display(Name = "Titlu")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Materia este obligatorie.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Materia trebuie să aibă între 2 și 100 de caractere.")]
    [Display(Name = "Materie")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Conținutul postării este obligatoriu.")]
    [StringLength(10000, MinimumLength = 5, ErrorMessage = "Conținutul trebuie să aibă cel puțin 5 caractere.")]
    [Display(Name = "Conținut")]
    public string TextContent { get; set; } = string.Empty;

    public string? ImagePath { get; set; }

    public string? VideoPath { get; set; }

    public string? YoutubeUrl { get; set; }

    [Display(Name = "Data publicării")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string UserId { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public ICollection<PostReaction> Reactions { get; set; } = new List<PostReaction>();
}