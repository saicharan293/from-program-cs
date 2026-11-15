
using Microsoft.EntityFrameworkCore;
using ProblemLibrary.Api.Models;

namespace ProblemLibrary.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        } 

        public DbSet<Problem> Problems { get; set; }
    }
}
