using DemoWebAPI4std.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoWebAPI4std.Data
{
    public class IssueDBContext:DbContext
    {
        public IssueDBContext(DbContextOptions<IssueDBContext>options):base(options) 
        { 

        }

        public DbSet<Issue> Issues { get; set; }
    }
}
