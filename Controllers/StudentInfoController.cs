using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NikiaWebApi.Data;
using NikiaWebApi.Models;

namespace NikiaWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentInfoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentInfoController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/StudentInfo
        // GET: api/StudentInfo/0
        // GET: api/StudentInfo/1
        [HttpGet("{id?}")]
        public async Task<ActionResult> GetStudentInfo(int? id)
        {
            if (id == null || id == 0)
            {
                var firstFive = await _context.StudentInfos
                    .OrderBy(s => s.Id)
                    .Take(5)
                    .ToListAsync();

                return Ok(firstFive);
            }

            var studentInfo = await _context.StudentInfos.FindAsync(id);

            if (studentInfo == null)
            {
                return NotFound();
            }

            return Ok(studentInfo);
        }

        // POST: api/StudentInfo
        [HttpPost]
        public async Task<ActionResult<StudentInfo>> CreateStudentInfo(StudentInfo studentInfo)
        {
            _context.StudentInfos.Add(studentInfo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStudentInfo), new { id = studentInfo.Id }, studentInfo);
        }

        // PUT: api/StudentInfo/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudentInfo(int id, StudentInfo studentInfo)
        {
            if (id != studentInfo.Id)
            {
                return BadRequest();
            }

            _context.Entry(studentInfo).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StudentInfoExists(id))
                {
                    return NotFound();
                }

                throw;
            }

            return NoContent();
        }

        // DELETE: api/StudentInfo/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudentInfo(int id)
        {
            var studentInfo = await _context.StudentInfos.FindAsync(id);

            if (studentInfo == null)
            {
                return NotFound();
            }

            _context.StudentInfos.Remove(studentInfo);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool StudentInfoExists(int id)
        {
            return _context.StudentInfos.Any(s => s.Id == id);
        }
    }
}
