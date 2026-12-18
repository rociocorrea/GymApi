using GymApi.DTOs.StudentDTOs;
using GymApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private static readonly List<Student> students = new();

        [HttpGet]
        public ActionResult<List<StudentResponseDTO>> GetStudents()
        {
            return students
                    .Select(s => new StudentResponseDTO(s))
                    .ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<StudentResponseDTO> GetStudentById(Guid id)
        {
            Student? student = students.FirstOrDefault(s => s.Id.Equals(id));

            if (student == null)
                return NotFound();

            StudentResponseDTO studentResponse = new StudentResponseDTO(student);

            return studentResponse;
        }

        [HttpPost]
        public IActionResult CreateStudent(StudentRequestDTO request)
        {
            Student student = new Student()
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                TrainingLevel = request.TrainingLevel,
                EnrollmentDate = request.EnrollmentDate,
                TrainerId = request.TrainerId
            };

            StudentResponseDTO response = new StudentResponseDTO(student);

            students.Add(student);

            return CreatedAtAction(nameof(GetStudentById),
                                new { id = student.Id }, response);
        }

        [HttpPatch("{id}")]
        public IActionResult EditStudent(Guid id, StudentRequestDTO request)
        {
            Student? student = students.FirstOrDefault(s => s.Id.Equals(id));

            if (student == null)
                return NotFound();

            student.FirstName = request.FirstName;
            student.LastName = request.LastName;
            student.Email = request.Email;
            student.PhoneNumber = request.PhoneNumber;
            student.TrainingLevel = request.TrainingLevel;
            student.EnrollmentDate = request.EnrollmentDate;
            student.TrainerId = request.TrainerId;

            return Ok(new StudentResponseDTO(student));
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(Guid id)
        {
            Student? student = students.FirstOrDefault(s => s.Id.Equals(id));

            if (student == null)
                return NotFound();

            students.Remove(student);
            return NoContent();
        }
    }
}