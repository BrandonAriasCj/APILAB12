using APILAB12.Models;
using APILAB12.Request;
using APILAB12.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APILAB12.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly DBContext _context;

        public StudentsController(DBContext context)
        {
            _context = context;
        }

        [HttpPost]
        public string Insert(StudentRequestV1 request)
        {
            try
            {
                var student = new Student
                {
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Email = request.Email,
                    PhoneNumber = request.PhoneNumber,
                    RegistrationDate = DateTime.Now,
                    IsActive = true,
                    IsDeleted = false
                };

                _context.Students.Add(student);
                _context.SaveChanges();

                return "Student registered successfully";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        [HttpGet]
        public List<StudentResponseV1> GetAll()
        {
            var students = _context.Students
                .Where(x => x.IsDeleted == false)
                .ToList();

            var response = students.Select(student => new StudentResponseV1
            {
                StudentId = student.StudentId,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Email = student.Email,
                PhoneNumber = student.PhoneNumber,
                RegistrationDate = student.RegistrationDate
            }).ToList();

            return response;
        }

        [HttpGet("{id}")]
        public StudentResponseV1 GetById(int id)
        {
            var student = _context.Students
                .FirstOrDefault(x => x.StudentId == id && x.IsDeleted == false);

            if (student == null)
            {
                return null;
            }

            return new StudentResponseV1
            {
                StudentId = student.StudentId,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Email = student.Email,
                PhoneNumber = student.PhoneNumber,
                RegistrationDate = student.RegistrationDate
            };
        }
    }
}