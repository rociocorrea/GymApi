/// <summary>
/// Workout Plan class for Students
/// </summary>

namespace GymApi.Models
{
    public class WorkoutPlan
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Guid StudentId { get; set; }
    }
}