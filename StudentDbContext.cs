using Microsoft.EntityFrameworkCore;
using StutendAPI.Models;

namespace StutendAPI.Data
{
    public class StudentDbContext : DbContext
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Student { get; set; }
    }
}