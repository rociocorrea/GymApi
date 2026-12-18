using System.ComponentModel.DataAnnotations;

/// <summary>
/// Trainer class for employees of the Gym
/// </summary>

namespace GymApi.Models
{
    public class Trainer
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "El Nombre es requerido.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "El Apellido es requerido.")]
        public string LastName { get; set; }
    }
}