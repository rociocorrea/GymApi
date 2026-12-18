using GymApi.Models;

/// <summary>
/// StudentResponseDto represents the data returned by the API.
/// </summary>

namespace GymApi.DTOs.StudentDTOs
{
    public class StudentResponseDTO
    {
        public Guid Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public TrainingLevel TrainingLevel { get; set; }

        public DateOnly EnrollmentDate { get; set; }

        // A Student can be created before a Trainer is assigned.
        public Guid? TrainerId { get; set; }

        public StudentResponseDTO(Student student)
        {
            Id = student.Id;
            FirstName = student.FirstName;
            LastName = student.LastName;
            Email = student.Email;
            PhoneNumber = student.PhoneNumber;
            TrainingLevel = student.TrainingLevel;
            EnrollmentDate = student.EnrollmentDate;
            TrainerId = student.TrainerId;
        }
    }
}