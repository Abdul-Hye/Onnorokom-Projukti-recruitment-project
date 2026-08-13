using System;
using System.Threading.Tasks;
using AssignmentApi.Data;
using AssignmentApi.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AssignmentApi.Tests;

public class SeedDataTests
{
    [Fact]
    public async Task InitializeAsync_ShouldSeedUsersAndAssignments()
    {
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var dbContext = new ApplicationDbContext(options);
        await dbContext.Database.MigrateAsync();

        await SeedData.InitializeAsync(dbContext);

        var admin = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == "admin@onnorokom.com");
        var teacher = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == "teacher@onnorokom.com");
        var student = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == "student@onnorokom.com");
        var classroom = await dbContext.Classrooms.FirstOrDefaultAsync();
        var subject = await dbContext.Subjects.FirstOrDefaultAsync();
        var assignment = await dbContext.Assignments.FirstOrDefaultAsync();

        Assert.NotNull(admin);
        Assert.Equal(Role.Admin, admin!.Role);
        Assert.NotNull(teacher);
        Assert.Equal(Role.Teacher, teacher!.Role);
        Assert.NotNull(student);
        Assert.Equal(Role.Student, student!.Role);
        Assert.NotNull(classroom);
        Assert.NotNull(subject);

        var enrollment = await dbContext.Enrollments.FirstOrDefaultAsync(e => e.StudentId == student!.Id);
        Assert.NotNull(enrollment);
        Assert.Equal(classroom!.Id, enrollment.ClassroomId);

        var teacherAssignment = await dbContext.TeacherAssignments.FirstOrDefaultAsync(ta => ta.TeacherId == teacher!.Id);
        Assert.NotNull(teacherAssignment);
        Assert.Equal(subject!.Id, teacherAssignment.SubjectId);
        Assert.Equal(classroom.Id, teacherAssignment.ClassroomId);
    }
}
