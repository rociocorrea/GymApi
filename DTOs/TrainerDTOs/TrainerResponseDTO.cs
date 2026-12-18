using GymApi.Models;

/// <summary>
/// TrainerResponseDto represents the data returned by the API.
/// </summary>

namespace GymApi.DTOs.TrainerDTOs
{
    public class TrainerResponseDTO
    {
        public Guid Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public TrainerResponseDTO(Trainer trainer)
        {
            Id = trainer.Id;
            FirstName = trainer.FirstName;
            LastName = trainer.LastName;
        }
    }
}