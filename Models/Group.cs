using DocumentFormat.OpenXml.Spreadsheet;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyDoAn.Models
{
    public class Group
    {
        public int Id { get; set; }

        [Required]
        public int SemesterId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        // Có thể tạo nhóm trước rồi mới gán đề tài
        public int? TopicId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties

        [ForeignKey(nameof(SemesterId))]
        public Semester Semester { get; set; } = null!;

        [ForeignKey(nameof(TopicId))]
        public Topic? Topic { get; set; }

        public ICollection<GroupMember> Members { get; set; } = new List<GroupMember>();

        public ICollection<Submission> Submissions { get; set; } = new List<Submission>();
    }
}