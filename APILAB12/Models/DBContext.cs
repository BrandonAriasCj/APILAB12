using Microsoft.EntityFrameworkCore;

namespace APILAB12.Models
{
    public class DBContext : DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=LAPTOP-624FH2CH;Database=Lab12DB; " +
                "Integrated Security=True;Trust Server Certificate=True ");
        }
        public DBContext(DbContextOptions<DBContext> options) : base(options)
        {
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Payment> Payments { get; set; }


    }
}
