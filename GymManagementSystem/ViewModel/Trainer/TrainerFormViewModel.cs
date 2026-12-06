using GymManagementSystem.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Views.Trainer
{
    public class TrainerFormViewModel
    {
        [Required]
        public string Name { get; set; } = default!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;

        [Required]
        public string Phone { get; set; } = default!;

        [Required]
        public DateOnly DateOfBirth { get; set; }

        [Required]
        public Gender Gender { get; set; }

        [Required]
        public DateTime HireDate { get; set; }

        [Required]
        public Specialties Specialty { get; set; }

        [Required]
        public int BuildingNumber { get; set; }

        [Required]
        public string Street { get; set; } = default!;

        [Required]
        public string City { get; set; } = default!;
    }
}