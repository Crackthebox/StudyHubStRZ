using System.ComponentModel.DataAnnotations;

namespace StudyHub.Models
{
    public class UserFollow
    {
        public int Id { get; set; }

        [Required]
        public string FollowerId { get; set; } = string.Empty;
        public ApplicationUser? Follower { get; set; }

        [Required]
        public string FollowedId { get; set; } = string.Empty;
        public ApplicationUser? Followed { get; set; }

        public RequestStatus Status { get; set; } = RequestStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}