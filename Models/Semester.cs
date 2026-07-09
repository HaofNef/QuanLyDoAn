using System.ComponentModel.DataAnnotations;

namespace QuanLyDoAn.Models
{
    public class Semester : IValidatableObject
    {
        public int Id { get; set; }

        [Display(Name = "Tên học kỳ")]
        [Required(ErrorMessage = "Vui lòng nhập tên học kỳ.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Ngày bắt đầu")]
        [Required(ErrorMessage = "Vui lòng chọn ngày bắt đầu.")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Display(Name = "Ngày kết thúc")]
        [Required(ErrorMessage = "Vui lòng chọn ngày kết thúc.")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public ICollection<Topic> Topics { get; set; } = new List<Topic>();
        public ICollection<Group> Groups { get; set; } = new List<Group>();
        public ICollection<Milestone> Milestones { get; set; } = new List<Milestone>();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StartDate >= EndDate)
            {
                yield return new ValidationResult(
                    "Ngày bắt đầu phải trước ngày kết thúc.",
                    new[] { nameof(StartDate), nameof(EndDate) });
            }
        }


    }
}