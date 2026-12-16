using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace StudyHub.ViewModels
{
    public class EditProfileViewModel
    {
        [Required(ErrorMessage = "Numele complet este obligatoriu.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Numele trebuie să aibă între 3 și 100 de caractere.")]
        [Display(Name = "Nume complet")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Descrierea este obligatorie.")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Descrierea trebuie să aibă între 10 și 500 de caractere.")]
        [Display(Name = "Surtă descriere")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Facultatea este obligatorie.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Numele facultății trebuie să aibă între 2 și 150 de caractere.")]
        [Display(Name = "Facultate")]
        public string Faculty { get; set; } = string.Empty;

        [Required(ErrorMessage = "Anul de studiu este obligatoriu.")]
        [Range(1, 6, ErrorMessage = "Anul de studiu trebuie să fie un număr între 1 și 6.")]
        [Display(Name = "An de studiu (1–6)")]
        public int? StudyYear { get; set; }

        [Display(Name = "Profil public (vizibil pentru toți utilizatorii)")]
        public bool IsPublic { get; set; } = true;

        // Păstrează calea pozei actuale pentru afișare și verificare
        public string? CurrentProfileImageUrl { get; set; }

        // Fișierul încărcat din formular
        [Display(Name = "Poză de profil")]
        public IFormFile? ProfileImage { get; set; }
    }
}
