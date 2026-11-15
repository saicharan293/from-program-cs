namespace ProblemLibrary.Api.Models
{
    public class Problem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Language { get; set; } = "csharp";
        public int SerialNumber { get; set; }
        public string Statement { get; set; } = string.Empty;
        public string Explanation { get; set;  } = string.Empty;

        public string? TimeComplexity { get; set; }
        public string? SpaceComplexity {  get; set; }
        public string? LeetcodeUrl { get; set; }
        public DateOnly PracticedDate { get; set; }
        public string? SolutionFilePath { get; set; }
    }
}
