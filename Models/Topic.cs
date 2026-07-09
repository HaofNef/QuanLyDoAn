using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyDoAn.Models
{
    public class Topic
    {
        public int Id { get; set; }

        [Required]
        public int SemesterId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Range(1, 20)]
        public int MaxGroups { get; set; } = 1;

        [Required]
        public string CreatedBy { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey(nameof(SemesterId))]
        public Semester Semester { get; set; } = null!;

        [ForeignKey(nameof(CreatedBy))]
        public ApplicationUser Creator { get; set; } = null!;

        public ICollection<Group> Groups { get; set; } = new List<Group>();
    }
}