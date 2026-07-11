using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StutendAPI.Data;
using StutendAPI.Models;

namespace StudentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly StudentDbContext _context;

        public StudentController(StudentDbContext context)
        {
            _context = context;
        }

        // GET: api/Student
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
        {
            return await _context.Student.ToListAsync();
        }

        // GET: api/Student/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetStudent(int id)
        {
            var student = await _context.Student.FindAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            return student;
        }

        // POST: api/Student
        [HttpPost]
        public async Task<ActionResult<Student>> PostStudent(Student student)
        {
            try
            {
                _context.Student.Add(student);
                await _context.SaveChangesAsync();

                return Ok(student);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException?.Message ?? ex.Message);
            }
        }

        // PUT: api/Student/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStudent(int id, Student student)
        {
            if (id != student.Id)
            {
                return BadRequest("ID mismatch");
            }

            var existingStudent = await _context.Student.FirstOrDefaultAsync(x => x.Id == id);

            if (existingStudent == null)
            {
                return NotFound("Student not found");
            }

            existingStudent.Name = student.Name;
            existingStudent.DOB = student.DOB;
            existingStudent.TotalMarks = student.TotalMarks;
            existingStudent.CGPA = student.CGPA;
            existingStudent.Mobile = student.Mobile;
            existingStudent.Address = student.Address;
            existingStudent.Email = student.Email;
            existingStudent.Course = student.Course;
            existingStudent.GraduationYear = student.GraduationYear;

            await _context.SaveChangesAsync();

            return Ok(existingStudent);
        }
        // DELETE: api/Student/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Student.FindAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            _context.Student.Remove(student);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
