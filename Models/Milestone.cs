using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyDoAn.Models
{
    public class Milestone : IValidatableObject
    {
        public int Id { get; set; }

        [Required]
        public int SemesterId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime Deadline { get; set; }

        [Range(1, 100)]
        public int OrderIndex { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey(nameof(SemesterId))]
        public Semester Semester { get; set; } = null!;

        public ICollection<Submission> Submissions { get; set; } = new List<Submission>();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StartDate >= Deadline)
            {
                yield return new ValidationResult(
                    "Ngày bắt đầu phải trước hạn chót.",
                    new[] { nameof(StartDate), nameof(Deadline) });
            }
        }
    }
}