using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using QuanLyDoAn.Models;

namespace QuanLyDoAn.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet
        public DbSet<Semester> Semesters { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<GroupMember> GroupMembers { get; set; }
        public DbSet<Milestone> Milestones { get; set; }
        public DbSet<Submission> Submissions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // =====================================================
            // UNIQUE INDEX
            // =====================================================

            // StudentCode không được trùng (cho phép null)
            builder.Entity<ApplicationUser>()
                .HasIndex(u => u.StudentCode)
                .IsUnique()
                .HasFilter("[StudentCode] IS NOT NULL");

            // Một sinh viên chỉ được ghi danh một lần trong một học kỳ
            builder.Entity<Enrollment>()
                .HasIndex(e => new { e.SemesterId, e.UserId })
                .IsUnique();

            // Một sinh viên không được nằm hai lần trong cùng nhóm
            builder.Entity<GroupMember>()
                .HasIndex(gm => new { gm.GroupId, gm.UserId })
                .IsUnique();

            // Một nhóm chỉ có một bài nộp cho một milestone
            builder.Entity<Submission>()
                .HasIndex(s => new { s.GroupId, s.MilestoneId })
                .IsUnique();

            // Tên nhóm không được trùng trong cùng học kỳ
            builder.Entity<Group>()
                .HasIndex(g => new { g.SemesterId, g.Name })
                .IsUnique();

            // Thứ tự milestone không được trùng trong cùng học kỳ
            builder.Entity<Milestone>()
                .HasIndex(m => new { m.SemesterId, m.OrderIndex })
                .IsUnique();

            // Đề tài không được trùng tên trong cùng học kỳ
            builder.Entity<Topic>()
                .HasIndex(t => new { t.SemesterId, t.Title })
                .IsUnique();


            // =====================================================
            // RELATIONSHIP
            // =====================================================

            // Enrollment -> Semester
            builder.Entity<Enrollment>()
                .HasOne(e => e.Semester)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.SemesterId)
                .OnDelete(DeleteBehavior.Restrict);

            // Enrollment -> User
            builder.Entity<Enrollment>()
                .HasOne(e => e.User)
                .WithMany(u => u.Enrollments)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Topic -> Semester
            builder.Entity<Topic>()
                .HasOne(t => t.Semester)
                .WithMany(s => s.Topics)
                .HasForeignKey(t => t.SemesterId)
                .OnDelete(DeleteBehavior.Restrict);

            // Topic -> Creator
            builder.Entity<Topic>()
                .HasOne(t => t.Creator)
                .WithMany()
                .HasForeignKey(t => t.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // Group -> Semester
            builder.Entity<Group>()
                .HasOne(g => g.Semester)
                .WithMany(s => s.Groups)
                .HasForeignKey(g => g.SemesterId)
                .OnDelete(DeleteBehavior.Restrict);

            // Group -> Topic
            builder.Entity<Group>()
                .HasOne(g => g.Topic)
                .WithMany(t => t.Groups)
                .HasForeignKey(g => g.TopicId)
                .OnDelete(DeleteBehavior.SetNull);

            // GroupMember -> Group
            builder.Entity<GroupMember>()
                .HasOne(gm => gm.Group)
                .WithMany(g => g.Members)
                .HasForeignKey(gm => gm.GroupId)
                .OnDelete(DeleteBehavior.Cascade);

            // GroupMember -> User
            builder.Entity<GroupMember>()
                .HasOne(gm => gm.User)
                .WithMany()
                .HasForeignKey(gm => gm.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Milestone -> Semester
            builder.Entity<Milestone>()
                .HasOne(m => m.Semester)
                .WithMany(s => s.Milestones)
                .HasForeignKey(m => m.SemesterId)
                .OnDelete(DeleteBehavior.Restrict);

            // Submission -> Group
            builder.Entity<Submission>()
                .HasOne(s => s.Group)
                .WithMany(g => g.Submissions)
                .HasForeignKey(s => s.GroupId)
                .OnDelete(DeleteBehavior.Cascade);

            // Submission -> Milestone
            builder.Entity<Submission>()
                .HasOne(s => s.Milestone)
                .WithMany(m => m.Submissions)
                .HasForeignKey(s => s.MilestoneId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Submission>()
     .Property(s => s.Score)
     .HasPrecision(4, 2);

            builder.Entity<Semester>()
    .HasIndex(s => s.Name)
    .IsUnique();
        }
    }
}