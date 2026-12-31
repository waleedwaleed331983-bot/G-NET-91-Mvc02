using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Session
{
    public class CreateSessionViewModel: IValidatableObject
    {
        [Required]
        public string Description { get; set; } = default!;

        [Range(1, 25)]
        public int Capacity { get; set; }
        [Required]
        public DateTime? StartDate { get; set; }
        [Required]
        public DateTime? EndDate { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Select a trainer")]
        public int TrainerId { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if(StartDate <= DateTime.Now)
            {
                yield return new ValidationResult("StartDate must be in the future", [nameof(StartDate)]);

            }
            if(EndDate <= StartDate)
            {
                yield return new ValidationResult("EndDate must be after StartDate", [nameof(EndDate)]);
            }
        }
    }
}
