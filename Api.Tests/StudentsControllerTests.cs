using Api.Controllers;
using Api.Data;
using Api.Models;
using Microsoft.AspNetCore.Mvc;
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

    [Fact]
    public async Task CreateStudent_ReturnsCreatedStudent()
    {
        await using var context = CreateContext();
        var controller = new StudentsController(context);

        var request = new CreateStudentRequest
        {
            FirstName = "Luca",
            LastName = "Verdi",
            Email = "luca.verdi@example.com",
            BirthDate = new DateTime(2002, 3, 15)
        };

        var result = await controller.CreateStudent(request);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var student = Assert.IsType<Student>(created.Value);
        Assert.Equal(nameof(StudentsController.GetStudent), created.ActionName);
        Assert.Equal(1, student.Id);
        Assert.Equal("Luca", student.FirstName);
        Assert.Equal("Verdi", student.LastName);
        Assert.Equal("luca.verdi@example.com", student.Email);
        Assert.Equal(new DateTime(2002, 3, 15), student.BirthDate);
        Assert.Single(await context.Students.ToListAsync());
    }

    [Fact]
    public async Task CreateStudent_ReturnsConflict_WhenEmailAlreadyExists()
    {
        await using var context = CreateContext();
        context.Students.Add(new Student
        {
            Id = 1,
            FirstName = "Mario",
            LastName = "Rossi",
            Email = "mario.rossi@example.com"
        });
        await context.SaveChangesAsync();

        var controller = new StudentsController(context);

        var result = await controller.CreateStudent(new CreateStudentRequest
        {
            FirstName = "Luisa",
            LastName = "Neri",
            Email = "mario.rossi@example.com"
        });

        Assert.IsType<ConflictObjectResult>(result.Result);
        Assert.Equal(1, await context.Students.CountAsync());
    }

    [Fact]
    public async Task CreateStudent_ReturnsBadRequest_WhenModelStateIsInvalid()
    {
        await using var context = CreateContext();
        var controller = new StudentsController(context);
        controller.ModelState.AddModelError(nameof(CreateStudentRequest.FirstName), "Required");

        var result = await controller.CreateStudent(new CreateStudentRequest());

        Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Empty(await context.Students.ToListAsync());
    }

    private static SchoolContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<SchoolContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new SchoolContext(options);
    }
}
