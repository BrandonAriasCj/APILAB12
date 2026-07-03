using APILAB12.Models;
using APILAB12.Request;
using APILAB12.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APILAB12.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly DBContext _context;

        public EnrollmentController(DBContext context)
        {
            _context = context;
        }

        [HttpPost]
        public string Insert(EnrollmentRequestV1 request)
        {
            try
            {
                var student = _context.Students
                    .FirstOrDefault(x => x.StudentId == request.StudentId
                                      && !x.IsDeleted);

                if (student == null)
                {
                    return "Student does not exist";
                }

                var course = _context.Courses
                    .FirstOrDefault(x => x.CourseId == request.CourseId
                                      && !x.IsDeleted);

                if (course == null)
                {
                    return "Course does not exist";
                }

                var enrollment = new Enrollment
                {
                    StudentId = request.StudentId,
                    CourseId = request.CourseId,
                    EnrollmentDate = DateTime.Now,
                    Status = "Active",
                    TotalAmount = request.TotalAmount,
                    IsDeleted = false
                };

                _context.Enrollments.Add(enrollment);
                _context.SaveChanges();

                return "Enrollment registered successfully";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        [HttpGet]
        public List<EnrollmentResponseV1> GetAll()
        {
            var response = _context.Enrollments
                .Where(x => !x.IsDeleted)
                .Include(x => x.Student)
                .Include(x => x.Course)
                .Select(x => new EnrollmentResponseV1
                {
                    EnrollmentId = x.EnrollmentId,
                    StudentId = x.StudentId,
                    StudentName = x.Student.FirstName + " " + x.Student.LastName,
                    CourseId = x.CourseId,
                    CourseName = x.Course.Name,
                    EnrollmentDate = x.EnrollmentDate,
                    Status = x.Status,
                    TotalAmount = x.TotalAmount
                })
                .ToList();

            return response;
        }

        [HttpGet("{id}")]
        public EnrollmentResponseV1 GetById(int id)
        {
            var enrollment = _context.Enrollments
                .Where(x => x.EnrollmentId == id && !x.IsDeleted)
                .Include(x => x.Student)
                .Include(x => x.Course)
                .Select(x => new EnrollmentResponseV1
                {
                    EnrollmentId = x.EnrollmentId,
                    StudentId = x.StudentId,
                    StudentName = x.Student.FirstName + " " + x.Student.LastName,
                    CourseId = x.CourseId,
                    CourseName = x.Course.Name,
                    EnrollmentDate = x.EnrollmentDate,
                    Status = x.Status,
                    TotalAmount = x.TotalAmount
                })
                .FirstOrDefault();

            return enrollment;
        }
    }
}