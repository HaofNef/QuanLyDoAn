using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyDoAn.Models
{
    public class GroupMember
    {
        public int Id { get; set; }

        [Required]
        public int GroupId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public bool IsLeader { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties

        [ForeignKey(nameof(GroupId))]
        public Group Group { get; set; } = null!;

        [ForeignKey(nameof(UserId))]
        public ApplicationUser User { get; set; } = null!;
    }
}