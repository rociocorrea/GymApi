using System.ComponentModel.DataAnnotations;
using GymApi.Models;

/// <summary>
/// StudentReq DTO to create Student
/// </summary>

namespace GymApi.DTOs.StudentDTOs
{
    public class StudentRequestDTO
    {
        [Required(ErrorMessage = "El Nombre es requerido.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "El Apellido es requerido.")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "El Email es requerido.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "El Teléfono es requerido.")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "El Nivel de Entrenamiento es requerido.")]
        public TrainingLevel TrainingLevel { get; set; }

        [Required(ErrorMessage = "La Fecha de Inscripción es requerida.")]
        public DateOnly EnrollmentDate { get; set; }

        // A Student can be created before a Trainer is assigned.
        public Guid? TrainerId { get; set; }
    }
}