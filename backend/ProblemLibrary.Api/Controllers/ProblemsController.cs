using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using ProblemLibrary.Api.Data;
using ProblemLibrary.Api.DTOs;
using ProblemLibrary.Api.Models;
using ProblemLibrary.Api.Services;

namespace ProblemLibrary.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ProblemsController : ControllerBase
    {
        //private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly MongoDbContext _context;

        private readonly ProblemMigrationService _migrationService;
        private readonly GeminiService _geminiService;
        public ProblemsController(MongoDbContext context, IWebHostEnvironment environment, ProblemMigrationService problemMigrationService, GeminiService geminiService)
        {
            _context = context;
            _environment = environment;
            _migrationService = problemMigrationService;
            _geminiService = geminiService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProblemDto request)
        {
            var allowedCategories = new[]
            {
                "Arrays", "Strings", "Dictionaries", "HashSet", "Linked Lists", "Recursion", "Sorting", "Searching", "Other"
            };

            var category = allowedCategories.FirstOrDefault(
                c => c.Equals(request.Category, StringComparison.OrdinalIgnoreCase)
            );

            if (category == null) return BadRequest("Invalid problem category.");

            var extensions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "csharp", ".cs" },
                { "python", ".py" },
                { "javascript", ".js" },
                { "java", ".java" },
                { "cpp", ".cpp" }
            };

            if(!extensions.TryGetValue(request.Language, out var extension))
            {
                return BadRequest("Unsupported programming language.");
            }

            var lastProblem = await _context.Problems
                .Find(p => p.Category == category)
                .SortByDescending(p => p.SerialNumber)
                .FirstOrDefaultAsync();

            var lastSerial = lastProblem?.SerialNumber ?? 0;

            var nextSerial = lastSerial + 1;
            var folderNo = nextSerial.ToString("D3");

            var relativePath = Path.Combine(
                "Solutions",
                category,
                folderNo,
                $"Solution{extension}"
            );

            var fullPath = Path.Combine(_environment.ContentRootPath, relativePath);

            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

            await System.IO.File.WriteAllTextAsync(fullPath, request.Code);

            var problem = new Problem
            {
                Title = request.Title,
                Category = category,
                Language = request.Language,
                Statement = request.Statement,
                Explanation = request.Explanation,
                TimeComplexity = request.TimeComplexity,
                SpaceComplexity = request.SpaceComplexity,
                LeetcodeUrl = request.LeetcodeUrl,
                PracticedDate = request.PracticedDate,
                SerialNumber = nextSerial,
                SolutionFilePath = relativePath
            };

            try
            {
                _context.Problems.InsertOneAsync(problem);
            }
            catch
            {
                System.IO.File.Delete(fullPath);
                throw;
            }

            return Created(
                $"/api/problems/{problem.Id}",
                new
                {
                    problem.Id,
                    problem.Title,
                    problem.Category,
                    problem.SerialNumber, 
                    problem.SolutionFilePath,
                }
            );
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var problems = await _context.Problems
                .Find(_ => true)
                .SortBy(p => p.Category)
                .ThenBy(p => p.SerialNumber)
                .ToListAsync();

            var response = new List<ProblemResponseDto>();

            foreach(var problem in problems)
            {
                response.Add(MapToResponse(problem));
            }

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById (string id)
        {
            var problem = await _context.Problems
                .Find(p => p.Id == id)
                .FirstOrDefaultAsync();
                
            
            if(problem == null)
            {
                return NotFound($"Problem with Id{id} was not found");
            }

            return Ok(MapToResponse(problem));
        }

        private ProblemResponseDto MapToResponse(Problem problem)
        {
            var relativePath = problem.SolutionFilePath?
                .Replace('\\', Path.DirectorySeparatorChar)
                .Replace('/', Path.DirectorySeparatorChar);


            var fullPath = Path.Combine(
                AppContext.BaseDirectory,
                relativePath ?? string.Empty
            );

            var code = System.IO.File.Exists(fullPath)
                ? System.IO.File.ReadAllText(fullPath)
                : string.Empty;

            return new ProblemResponseDto
            {
                Id = problem.Id,
                Title = problem.Title,
                Category = problem.Category,
                SerialNumber = problem.SerialNumber,
                Language = problem.Language,
                Statement = problem.Statement,
                Code = code,
                Explanation = problem.Explanation,
                TimeComplexity = problem.TimeComplexity,
                SpaceComplexity = problem.SpaceComplexity,
                LeetcodeUrl = problem.LeetcodeUrl,
                PracticedDate = problem.PracticedDate,
                SolutionFilePath = problem.SolutionFilePath
            };
        }

        private async Task<List<ProblemResponseDto>> GetAllProblemsAsync()
        {
            var problems = await _context.Problems
                .Find(_ => true)
                .SortBy(p => p.Category)
                .ThenBy(p => p.SerialNumber)
                .ToListAsync();

            return problems
                .Select(MapToResponse)
                .ToList();
        }

        [HttpGet("test-readme")]
        public async Task<IActionResult> TestReadme()
        {
            var problems = await GetAllProblemsAsync();

            var generatedProblems = new List<object>();

            foreach (var problem in problems)
            {
                if (string.IsNullOrWhiteSpace(problem.Code))
                    continue;

                var metadata = await _geminiService.GenerateMetadataAsync(problem.Code);

                generatedProblems.Add(new
                {
                    problem.Title,
                    problem.Category,
                    metadata.Statement,
                    problem.Code,
                    metadata.Explanation,
                    metadata.TimeComplexity,
                    metadata.SpaceComplexity
                });
            }

            return Ok(new
            {
                TotalProblems = problems.Count,
                GeneratedProblems = generatedProblems.Count,
                Problems = generatedProblems
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, CreateProblemDto request)
        {
            if(!MongoDB.Bson.ObjectId.TryParse(id, out _))
            {
                return BadRequest("Invalid Problem Id");
            }


            var problem = await _context.Problems.Find(p => p.Id == id).FirstOrDefaultAsync();

            if(problem == null) return NotFound($"Problem with Id {id} was not found.");

            var allowedCategories = new[]
            {
                "Arrays", "Strings", "Dictionaries", "HashSet", "Recursion", "Linked Lists", "Sorting", "Searching", "Other"
            };

            var category = allowedCategories.FirstOrDefault(
                c => c.Equals(request.Category, StringComparison.OrdinalIgnoreCase)
            );

            if(category == null) return BadRequest("Invalid Problem Category.");

            var extensions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "csharp", ".cs" },
                { "python", ".py" },
                { "javascript", ".js" },
                { "java", ".java" },
                { "cpp", ".cpp" }
            };

            if(!extensions.TryGetValue(request.Language, out var extension))
            {
                return BadRequest("Unsupported Programming Language");
            }

            int serialNumber = problem.SerialNumber;

            if(problem.Category != category)
            {
                var lastProblem = await _context.Problems
                    .Find(p => p.Category == category)
                    .SortByDescending(p => p.SerialNumber)
                    .FirstOrDefaultAsync();

                var lastSerial = lastProblem?.SerialNumber ?? 0;
                
                serialNumber = lastSerial + 1;
            }

            var folderNo = serialNumber.ToString("D3");

            var relativePath = Path.Combine(
                "Solutions",
                category,
                folderNo,
                $"Solution{extension}"
            );

            var fullPath = Path.Combine(_environment.ContentRootPath, relativePath);

            var oldPath = Path.Combine(_environment.ContentRootPath, problem.SolutionFilePath ?? string.Empty);

            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

            await System.IO.File.WriteAllTextAsync(fullPath, request.Code);

            problem.Title = request.Title;
            problem.Category = category;
            problem.SerialNumber = serialNumber;
            problem.Language = request.Language;
            problem.Statement = request.Statement;
            problem.Explanation = request.Explanation;
            problem.TimeComplexity = request.TimeComplexity;
            problem.SpaceComplexity = request.SpaceComplexity;
            problem.LeetcodeUrl = request.LeetcodeUrl;
            problem.PracticedDate = request.PracticedDate;
            problem.SolutionFilePath = relativePath;

            try
            {
                //await _context.SaveChangesAsync();
                var result = await _context.Problems.ReplaceOneAsync( p => p.Id == id, problem );

                if(result.MatchedCount == 0)
                {
                    if(!string.Equals(oldPath, fullPath, StringComparison.OrdinalIgnoreCase))
                    {
                        System.IO.File.Delete(fullPath);
                    }

                    return NotFound($"Problem with Id {id} was not found.");
                }
            }
            catch
            {
                if(!string.Equals(oldPath, fullPath, StringComparison.OrdinalIgnoreCase))
                {
                    System.IO.File.Delete(fullPath);
                }

                throw;
            }

            if(!string.Equals(oldPath, fullPath, StringComparison.OrdinalIgnoreCase))
            {
                if (System.IO.File.Exists(oldPath))
                {
                    System.IO.File.Delete(oldPath);
                }
            }

            return Ok(MapToResponse(problem));
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {

            if(!MongoDB.Bson.ObjectId.TryParse(id, out _))
            {
                return BadRequest("Invalid problem ID.");
            }


            // 1. Find the problem
            var problem = await _context.Problems.Find(p => p.Id == id).FirstOrDefaultAsync();

            if (problem == null)
            {
                return NotFound($"Problem with ID {id} was not found.");
            }

            // 2. Get the solution file path
            var solutionsRoot = Path.GetFullPath( Path.Combine(_environment.ContentRootPath, "Solutions" ));

            var fullPath = Path.GetFullPath( Path.Combine( _environment.ContentRootPath, problem.SolutionFilePath ?? string.Empty ));

            // 3. Ensure the file is inside the Solutions directory
            var relativePath = Path.GetRelativePath(solutionsRoot, fullPath);

            if (relativePath == ".." ||
                relativePath.StartsWith(".." + Path.DirectorySeparatorChar) ||
                Path.IsPathRooted(relativePath))
            {
                return BadRequest("Invalid solution file path.");
            }

            // 4. Delete the database record
            var result = await _context.Problems.DeleteOneAsync(p => p.Id == id);

            if(result.DeletedCount == 0)
            {
                return NotFound($"Problem with ID {id} was not found.");
            }

            // 5. Delete the physical solution file
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }

            return NoContent();
        }

        [HttpPost("migrate-solutions")]
        public async Task<IActionResult> MigrateSolutions()
        {
            var importedCount =
                await _migrationService.MigrateSolutionsAsync();

            return Ok(new
            {
                Message = "Migration completed successfully.",
                ImportedCount = importedCount
            });
        }

        [HttpGet("test-gemini")]
        public async Task<IActionResult> TestGemini( [FromServices] GeminiService geminiService)
        {
            var result = await geminiService.GenerateTextAsync("Explain what a HashSet is in C# in two simple sentences.");

            return Ok(new
            {
                Message = "Gemini connection successful!",
                Response = result
            });
        }


        [HttpPost("{id}/generate-metadata")]
        public async Task<IActionResult> GenerateMetadata(string id)
        {
            // 1. Find the problem in MongoDB
            var problem = await _context.Problems
                .Find(p => p.Id == id)
                .FirstOrDefaultAsync();

            if (problem == null)
            {
                return NotFound($"Problem with ID {id} was not found.");
            }

            // 2. Check whether the solution file path exists
            if (string.IsNullOrWhiteSpace(problem.SolutionFilePath))
            {
                return BadRequest("Solution file path is missing.");
            }

            // 3. Resolve the relative path to an absolute path
            var solutionPath = Path.GetFullPath(
                Path.Combine(
                    _environment.ContentRootPath,
                    problem.SolutionFilePath
                )
            );

            // 4. Ensure the file is inside the Solutions directory
            var solutionsRoot = Path.GetFullPath(
                Path.Combine(_environment.ContentRootPath, "Solutions")
            );

            var relativePath = Path.GetRelativePath(
                solutionsRoot,
                solutionPath
            );

            if (relativePath == ".." ||
                relativePath.StartsWith(
                    ".." + Path.DirectorySeparatorChar,
                    StringComparison.Ordinal) ||
                Path.IsPathRooted(relativePath))
            {
                return BadRequest("Invalid solution file path.");
            }

            // 5. Check whether the file exists
            if (!System.IO.File.Exists(solutionPath))
            {
                return NotFound("Solution source file was not found.");
            }

            // 6. Read the actual C# source code
            var sourceCode = await System.IO.File.ReadAllTextAsync(solutionPath);

            // 7. Ask Gemini to generate metadata
            var metadata = await _geminiService.GenerateMetadataAsync(sourceCode);

            // 8. Return the generated draft
            return Ok(metadata);
        }


    }
}
