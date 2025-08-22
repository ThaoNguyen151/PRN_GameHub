using DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Dtos
{
    public class GameDto
    {
        public int GameId { get; set; }
        [Required]
        [StringLength(30, ErrorMessage = "The game name cannot be more than 30 characters.")]
        [RegularExpression(@"^[A-Z].*$", ErrorMessage = "The first character of the game name must be uppercase.")]
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        [Required]
        [Range(0.01, 1000, ErrorMessage = "Price must be greater than 0 and less than 1000.")]
        public decimal Price { get; set; }
        [Required]
        [CustomValidation(typeof(GameDto), nameof(ValidateReleaseDate))]
        public DateOnly? ReleaseDate { get; set; }

        public static ValidationResult ValidateReleaseDate(DateOnly? releaseDate, ValidationContext context)
        {
            if (releaseDate.HasValue && releaseDate.Value >= DateOnly.FromDateTime(DateTime.Now))
            {
                return new ValidationResult("Release date must be before today.");
            }
            return ValidationResult.Success;
        }
        public int? DeveloperId { get; set; }
        public int? CategoryId { get; set; }
        public string? AgeRating { get; set; }
        public long? GameSize { get; set; }
        public string? Version { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
