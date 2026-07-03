using APILAB12.Models;
using APILAB12.Request;
using APILAB12.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APILAB12.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly DBContext _context;

        public CourseController(DBContext context)
        {
            _context = context;
        }

        [HttpPost]
        public string Insert(CourseRequestV1 request)
        {
            try
            {
                var instructor = _context.Instructors
                    .FirstOrDefault(x => x.InstructorId == request.InstructorId
                                      && x.IsDeleted == false);

                if (instructor == null)
                {
                    return "Instructor does not exist";
                }

                var course = new Course
                {
                    Name = request.Name,
                    Description = request.Description,
                    Price = request.Price,
                    DurationHours = request.DurationHours,
                    InstructorId = request.InstructorId,
                    IsActive = true,
                    IsDeleted = false
                };

                _context.Courses.Add(course);
                _context.SaveChanges();

                return "Course created successfully";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        [HttpGet]
        public List<CourseResponseV1> GetAll()
        {
            var response = _context.Courses
                .Where(c => !c.IsDeleted)
                .Include(c => c.Instructor)
                .Select(c => new CourseResponseV1
                {
                    CourseId = c.CourseId,
                    Name = c.Name,
                    Description = c.Description,
                    Price = c.Price,
                    DurationHours = c.DurationHours,
                    InstructorId = c.InstructorId,
                    InstructorName = c.Instructor.FirstName + " " + c.Instructor.LastName
                })
                .ToList();

            return response;
        }

        [HttpGet("{id}")]
        public CourseResponseV1 GetById(int id)
        {
            var course = _context.Courses
                .Where(c => c.CourseId == id && !c.IsDeleted)
                .Include(c => c.Instructor)
                .Select(c => new CourseResponseV1
                {
                    CourseId = c.CourseId,
                    Name = c.Name,
                    Description = c.Description,
                    Price = c.Price,
                    DurationHours = c.DurationHours,
                    InstructorId = c.InstructorId,
                    InstructorName = c.Instructor.FirstName + " " + c.Instructor.LastName
                })
                .FirstOrDefault();

            return course;
        }
    }
}