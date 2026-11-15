using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProblemLibrary.Api.Data;
using ProblemLibrary.Api.DTOs;
using ProblemLibrary.Api.Models;

namespace ProblemLibrary.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ProblemsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        public ProblemsController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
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

            var lastSerial = await _context.Problems
                .Where(p => p.Category == category)
                .Select(p => (int?)p.SerialNumber)
                .MaxAsync() ?? 0;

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
                _context.Problems.Add(problem);
                await _context.SaveChangesAsync();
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
            .OrderBy(p => p.Category)
            .ThenBy(p => p.SerialNumber)
            .ToListAsync();

            var response = new List<ProblemResponseDto>();

            foreach(var problem in problems)
            {
                response.Add(MapToResponse(problem));
            }

            return Ok(response);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById (int id)
        {
            var problem = await _context.Problems
                .FirstOrDefaultAsync(p => p.Id == id);
            
            if(problem == null)
            {
                return NotFound($"Problem with Id{id} was not found");
            }

            return Ok(MapToResponse(problem));
        }

        private ProblemResponseDto MapToResponse(Problem problem)
        {
            var fullPath = Path.Combine(_environment.ContentRootPath, problem.SolutionFilePath ?? string.Empty);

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
                PracticedDate = problem.PracticedDate
            };
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, CreateProblemDto request)
        {
            var problem = await _context.Problems.FirstOrDefaultAsync(p => p.Id == id);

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
                var lastSerial = await _context.Problems
                    .Where(p => p.Category == category)
                    .Select(p => (int?)p.SerialNumber)
                    .MaxAsync() ?? 0;
                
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
                await _context.SaveChangesAsync();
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


        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            // 1. Find the problem
            var problem = await _context.Problems.FirstOrDefaultAsync(p => p.Id == id);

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
            _context.Problems.Remove(problem);
            await _context.SaveChangesAsync();

            // 5. Delete the physical solution file
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }

            return NoContent();
        }

    }
}
