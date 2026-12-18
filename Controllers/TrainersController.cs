using GymApi.DTOs.TrainerDTOs;
using GymApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrainersController : ControllerBase
    {
        private static readonly List<Trainer> trainers = new();

        [HttpGet]
        public ActionResult<List<TrainerResponseDTO>> GetTrainers()
        {
            return trainers
                    .Select(t => new TrainerResponseDTO(t))
                    .ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<TrainerResponseDTO> GetTrainerById(Guid id)
        {
            Trainer? trainer = trainers.FirstOrDefault(s => s.Id.Equals(id));

            if (trainer == null)
                return NotFound();

            TrainerResponseDTO studentResponse = new TrainerResponseDTO(trainer);

            return studentResponse;
        }

        [HttpPost]
        public IActionResult CreateTrainer(TrainerRequestDTO request)
        {
            Trainer trainer = new Trainer()
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName,
                LastName = request.LastName,
            };

            TrainerResponseDTO response = new TrainerResponseDTO(trainer);

            trainers.Add(trainer);

            return CreatedAtAction(nameof(GetTrainerById),
                                new { id = trainer.Id }, response);
        }

        [HttpPatch("{id}")]
        public IActionResult EditTrainer(Guid id, TrainerRequestDTO request)
        {
            Trainer? trainer = trainers.FirstOrDefault(s => s.Id.Equals(id));

            if (trainer == null)
                return NotFound();

            trainer.FirstName = request.FirstName;
            trainer.LastName = request.LastName;

            return Ok(new TrainerResponseDTO(trainer));
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(Guid id)
        {
            Trainer? trainer = trainers.FirstOrDefault(s => s.Id.Equals(id));

            if (trainer == null)
                return NotFound();

            trainers.Remove(trainer);
            return NoContent();
        }
    }
}