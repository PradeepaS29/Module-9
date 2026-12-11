using Microsoft.AspNetCore.Mvc;
using Module_9.Models;

namespace Module_9.Controllers;

[ApiController]
[Route("[controller]")]
public class StudentsController(ILogger<StudentsController> logger) : ControllerBase
{
    private static readonly Student[] Students =
    [
        new Student { Id = 1, Name = "Alice Johnson", Course = "Computer Science" },
        new Student { Id = 2, Name = "Brian Smith", Course = "Information Technology" },
        new Student { Id = 3, Name = "Cathy Williams", Course = "Software Engineering" }
    ];

    [HttpGet("{studentId:int}")]
    public ActionResult<Student> GetById(int studentId)
    {
        try
        {
            var student = Students.SingleOrDefault(currentStudent => currentStudent.Id == studentId);

            if (student is null)
            {
                logger.LogWarning("Student lookup failed because StudentId {StudentId} does not exist", studentId);
                return NotFound();
            }

            logger.LogInformation("Student {StudentId} was successfully retrieved", studentId);
            return Ok(student);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while looking up StudentId {StudentId}", studentId);
            return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
        }
    }

    [HttpGet("simulate-error")]
    public ActionResult SimulateError()
    {
        try
        {
            throw new InvalidOperationException("This is a simulated student API failure.");
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while simulating a student API failure");
            return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
        }
    }
}
