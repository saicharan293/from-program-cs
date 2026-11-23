
using MongoDB.Driver;
using ProblemLibrary.Api.Data;
using ProblemLibrary.Api.Models;

namespace ProblemLibrary.Api.Services
{
    public class ProblemMigrationService
    {
        private readonly MongoDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProblemMigrationService(
            MongoDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<int> MigrateSolutionsAsync()
        {
            var solutionsRoot = Path.Combine( _environment.ContentRootPath,"Solutions" );

            if (!Directory.Exists(solutionsRoot))
                throw new DirectoryNotFoundException( "Solutions directory not found." );

            int totalImported = 0;

            var categories = Directory.GetDirectories(solutionsRoot);

            foreach (var categoryPath in categories)
            {
                var category = Path.GetFileName(categoryPath);

                var solutionFiles = Directory.GetFiles( categoryPath, "Solution.cs", SearchOption.AllDirectories );

                var existingProblems = await _context.Problems
                    .Find(p => p.Category == category)
                    .ToListAsync();

                int serialNumber = existingProblems
                    .Select(p => p.SerialNumber)
                    .DefaultIfEmpty(0)
                    .Max() + 1;

                foreach (var filePath in solutionFiles.OrderBy(x => x))
                {
                    var relativePath = Path.GetRelativePath(
                        _environment.ContentRootPath,
                        filePath
                    ).Replace('\\', '/');

                    var alreadyExists = await _context.Problems
                        .Find(p => p.SolutionFilePath == relativePath)
                        .AnyAsync();

                    if (alreadyExists)
                        continue;

                    var problem = new Problem
                    {
                        Title = string.Empty,
                        Category = category,
                        Language = "csharp",
                        SerialNumber = serialNumber,
                        Statement = string.Empty,
                        Explanation = string.Empty,
                        TimeComplexity = null,
                        SpaceComplexity = null,
                        LeetcodeUrl = null,
                        PracticedDate = null,
                        SolutionFilePath = relativePath
                    };

                    await _context.Problems.InsertOneAsync(problem);

                    totalImported++;
                    serialNumber++;
                }
            }

            return totalImported;
        }
    }
}
