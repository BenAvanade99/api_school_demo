using Api.Controllers;
using Api.Data;
using Api.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Api.Tests;

public class StudentsControllerTests
{
    [Fact]
    public async Task GetStudents_ReturnsAllStudents()
    {
        await using var context = CreateContext();
        context.Students.AddRange(
            new Student
            {
                Id = 1,
                FirstName = "Mario",
                LastName = "Rossi",
                Email = "mario.rossi@example.com",
                BirthDate = new DateTime(2000, 1, 1),
                EnrollmentDate = new DateTime(2024, 9, 1)
            },
            new Student
            {
                Id = 2,
                FirstName = "Anna",
                LastName = "Bianchi",
                Email = "anna.bianchi@example.com",
                BirthDate = new DateTime(2001, 5, 12),
                EnrollmentDate = new DateTime(2024, 9, 2)
            });
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var controller = new StudentsController(context);

        var result = await controller.GetStudents();

        var students = Assert.IsAssignableFrom<IEnumerable<Student>>(result.Value);
        var studentList = students.ToList();
        Assert.Equal(2, studentList.Count);
        Assert.Empty(context.ChangeTracker.Entries<Student>());
        Assert.Equal(1, studentList[0].Id);
        Assert.Equal("Mario", studentList[0].FirstName);
        Assert.Equal(2, studentList[1].Id);
        Assert.Equal("Anna", studentList[1].FirstName);
    }

    private static SchoolContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<SchoolContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new SchoolContext(options);
    }
}
