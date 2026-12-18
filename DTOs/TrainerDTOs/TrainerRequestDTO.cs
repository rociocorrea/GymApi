using System.ComponentModel.DataAnnotations;

/// <summary>
/// TrainerReq DTO to create Trainer
/// </summary>

namespace GymApi.DTOs.TrainerDTOs
{
    public class TrainerRequestDTO
    {
        [Required(ErrorMessage = "El Nombre es requerido.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "El Apellido es requerido.")]
        public string LastName { get; set; }
    }
}