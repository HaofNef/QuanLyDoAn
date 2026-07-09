using QuanLyDoAn.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyDoAn.Models
{
    public class Submission : IValidatableObject
    {
        public int Id { get; set; }

        [Required]
        public int GroupId { get; set; }

        [Required]
        public int MilestoneId { get; set; }

        [DataType(DataType.MultilineText)]
        [StringLength(2000)]
        public string? Content { get; set; } // Nullable — rỗng khi dòng mới được sinh tự động, chưa nộp

        [StringLength(500)]
        public string? FileUrl { get; set; }

        [StringLength(500)]
        public string? RepoLink { get; set; }

        public SubmissionStatus Status { get; set; } = SubmissionStatus.NotSubmitted;

        public DateTime? SubmittedAt { get; set; }

        [StringLength(1000)]
        public string? Feedback { get; set; }

        [Range(0, 10)]
        public decimal? Score { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey(nameof(GroupId))]
        public Group Group { get; set; } = null!;

        [ForeignKey(nameof(MilestoneId))]
        public Milestone Milestone { get; set; } = null!;

        // Validation
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Status != SubmissionStatus.NotSubmitted)
            {
                bool hasContent = !string.IsNullOrWhiteSpace(Content);
                bool hasFile = !string.IsNullOrWhiteSpace(FileUrl);
                bool hasRepo = !string.IsNullOrWhiteSpace(RepoLink);

                if (!hasContent && !hasFile && !hasRepo)
                {
                    yield return new ValidationResult(
                        "Cần có ít nhất nội dung, file hoặc liên kết GitHub.",
                        new[]
                        {
                nameof(Content),
                nameof(FileUrl),
                nameof(RepoLink)
                        });
                }

                if (!SubmittedAt.HasValue)
                {
                    yield return new ValidationResult(
                        "Thiếu thời gian nộp.",
                        new[] { nameof(SubmittedAt) });
                }
            }
        }
    }
}