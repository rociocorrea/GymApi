using System.ComponentModel.DataAnnotations;

/// <summary>
/// Student class for members of the Gym
/// </summary>

namespace GymApi.Models
{
    public class Student
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "El Nombre es requerido.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "El Apellido es requerido.")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "El Email es requerido.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "El Teléfono es requerido.")]
        public string PhoneNumber { get; set; }
        public TrainingLevel TrainingLevel { get; set; }
        public DateOnly EnrollmentDate { get; set; }

        // A Student can be created before a Trainer is assigned.
        public Guid? TrainerId { get; set; }

        //Navigation property
        public Trainer? Trainer { get; set; }
    }
}