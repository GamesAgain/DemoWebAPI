using DemoWebAPI4std.Data;
using DemoWebAPI4std.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DemoWebAPI4std.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IssueController : Controller
    {
        private readonly IssueDBContext _context;
        public IssueController(IssueDBContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IEnumerable<Issue>> Get()
        {
            return await _context.Issues.ToListAsync();
        }
        [HttpGet("id")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> Get(int id)
        {
            var issue = await _context.Issues.FindAsync(id);
            return issue == null? NotFound() : Ok(issue);
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> Create(Issue issue)
        {
           await _context.Issues.AddAsync(issue);
            await _context.SaveChangesAsync();  
            return CreatedAtAction(nameof(Issue), issue); 
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(int id, Issue issue)
        {
            if (id != issue.id) return BadRequest();
            _context.Entry(issue).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var issue = await _context.Issues.FindAsync(id);
            if (issue == null) return NotFound();
            _context.Issues.Remove(issue); 
            await _context.SaveChangesAsync();
            return NoContent();
        }



    }
}
