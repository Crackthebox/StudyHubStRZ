using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace StudyHub.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "Numele complet este obligatoriu.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Numele trebuie să aibă între 3 și 100 de caractere.")]
        [Display(Name = "Nume complet")]
        public string FullName { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Descrierea poate avea maxim 500 de caractere.")]
        [Display(Name = "Descriere")]
        public string? Description { get; set; }

        [Display(Name = "Poză de profil")]
        public string ProfileImageUrl { get; set; } = "/images/default-avatar.png";

        [StringLength(150, ErrorMessage = "Numele facultății este prea lung.")]
        [Display(Name = "Facultate")]
        public string? Faculty { get; set; }

        [Range(1, 6, ErrorMessage = "Anul de studiu trebuie să fie un număr între 1 și 6.")]
        [Display(Name = "An de studiu")]
        public int? StudyYear { get; set; }

        [Display(Name = "Profil public")]
        public bool IsPublic { get; set; } = true;

        public ICollection<StudyGroup> CreatedGroups { get; set; } = new List<StudyGroup>();
        public ICollection<GroupMember> GroupMemberships { get; set; } = new List<GroupMember>();
        public ICollection<GroupMessage> GroupMessages { get; set; } = new List<GroupMessage>();
        public ICollection<Post> Posts { get; set; } = new List<Post>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<PostReaction> Reactions { get; set; } = new List<PostReaction>();
        public ICollection<UserFollow> Following { get; set; } = new List<UserFollow>();
        public ICollection<UserFollow> Followers { get; set; } = new List<UserFollow>();
    }
}