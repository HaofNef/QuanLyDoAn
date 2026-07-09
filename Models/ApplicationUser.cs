using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace QuanLyDoAn.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        // Chỉ có giá trị với role Student, null với Admin
        [StringLength(20)]
        public string? StudentCode { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property: 1 user có thể có nhiều lần ghi danh (nhiều kỳ)
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}