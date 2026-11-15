using System.ComponentModel.DataAnnotations;

namespace ProblemLibrary.Api.DTOs
{
    public class CreateProblemDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Category { get; set;  } = string.Empty;

        [Required]
        public string Language { get; set; } = "csharp";

        [Required]
        public string Statement { get; set; } = string.Empty;

        [Required]
        [MinLength(1)]
        public string Code {  get; set; } = string.Empty;

        [Required]
        public string Explanation { get; set; } = string.Empty;

        public string? TimeComplexity { get; set; }
        public string? SpaceComplexity { get; set; }
        public string? LeetcodeUrl { get; set; }
        public DateOnly PracticedDate { get; set; }
    }
}
