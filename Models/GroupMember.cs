using System.ComponentModel.DataAnnotations;

namespace StudyHub.Models
{
    public class GroupMember
    {
        public int Id { get; set; }

        [Required]
        public int StudyGroupId { get; set; }
        public StudyGroup? StudyGroup { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public RequestStatus Status { get; set; } = RequestStatus.Pending;

        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    }
}