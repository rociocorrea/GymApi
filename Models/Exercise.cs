/// <summary>
/// Exercise class for Workout Plans
/// </summary>

namespace GymApi.Models
{
    public class Exercise
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string MuscleGroup { get; set; }
    }
}