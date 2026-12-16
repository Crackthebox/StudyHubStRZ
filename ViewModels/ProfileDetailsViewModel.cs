using StudyHub.Models;

namespace StudyHub.ViewModels
{
    public class ProfileDetailsViewModel
    {
        public ApplicationUser User { get; set; } = null!;

        public bool CanViewFullProfile { get; set; }

        public bool IsOwner { get; set; }

        public string FollowStatus { get; set; } = "None";

        public List<Post> Posts { get; set; } = new();
    }
}
