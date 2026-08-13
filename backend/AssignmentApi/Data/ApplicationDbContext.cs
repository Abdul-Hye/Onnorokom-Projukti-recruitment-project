using AssignmentApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AssignmentApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Classroom> Classrooms { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<Submission> Submissions { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<TeacherAssignment> TeacherAssignments { get; set; }
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // User unique email index
            builder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // User unique numeric ID index
            builder.Entity<User>()
                .HasIndex(u => u.NumericId)
                .IsUnique();

            // Password reset token configuration
            builder.Entity<PasswordResetToken>()
                .HasOne(prt => prt.User)
                .WithMany(u => u.PasswordResetTokens)
                .HasForeignKey(prt => prt.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<PasswordResetToken>()
                .HasIndex(prt => prt.Token)
                .IsUnique();

            // Enrollment: Student <-> Classroom (many-to-many)
            builder.Entity<Enrollment>()
                .HasIndex(e => new { e.StudentId, e.ClassroomId })
                .IsUnique();

            builder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany()
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Enrollment>()
                .HasOne(e => e.Classroom)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.ClassroomId)
                .OnDelete(DeleteBehavior.Cascade);

            // TeacherAssignment: Teacher <-> Subject <-> Classroom (many-to-many)
            builder.Entity<TeacherAssignment>()
                .HasIndex(ta => new { ta.TeacherId, ta.SubjectId, ta.ClassroomId })
                .IsUnique();

            builder.Entity<TeacherAssignment>()
                .HasOne(ta => ta.Teacher)
                .WithMany()
                .HasForeignKey(ta => ta.TeacherId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<TeacherAssignment>()
                .HasOne(ta => ta.Subject)
                .WithMany(s => s.TeacherAssignments)
                .HasForeignKey(ta => ta.SubjectId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<TeacherAssignment>()
                .HasOne(ta => ta.Classroom)
                .WithMany(c => c.TeacherAssignments)
                .HasForeignKey(ta => ta.ClassroomId)
                .OnDelete(DeleteBehavior.Cascade);

            // Subject <-> Assignment (one-to-many)
            builder.Entity<Subject>()
                .HasMany(s => s.Assignments)
                .WithOne(a => a.Subject)
                .HasForeignKey(a => a.SubjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // Subject has no direct relationship to Classroom
            // Relationship is through TeacherAssignment (Teacher + Subject + Classroom)

            // Classroom <-> Assignment (one-to-many)
            builder.Entity<Classroom>()
                .HasMany(c => c.Assignments)
                .WithOne(a => a.Classroom)
                .HasForeignKey(a => a.ClassroomId)
                .OnDelete(DeleteBehavior.Cascade);

            // User (Teacher) <-> Assignment (one-to-many)
            builder.Entity<Assignment>()
                .HasOne(a => a.CreatedBy)
                .WithMany()
                .HasForeignKey(a => a.CreatedById)
                .OnDelete(DeleteBehavior.Cascade);

            // Assignment <-> Submission (one-to-many)
            builder.Entity<Assignment>()
                .HasMany(a => a.Submissions)
                .WithOne(s => s.Assignment)
                .HasForeignKey(s => s.AssignmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Submission: unique constraint on (AssignmentId, StudentId)
            builder.Entity<Submission>()
                .HasIndex(s => new { s.AssignmentId, s.StudentId })
                .IsUnique();

            builder.Entity<Submission>()
                .HasOne(s => s.Student)
                .WithMany()
                .HasForeignKey(s => s.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
