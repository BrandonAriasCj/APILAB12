using APILAB12.Models;
using APILAB12.Request;
using APILAB12.Response;
using Microsoft.AspNetCore.Mvc;

namespace APILAB12.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class InstructorController : ControllerBase
    {
        private readonly DBContext _context;

        public InstructorController(DBContext context)
        {
            _context = context;
        }

        [HttpPost]
        public string Insert(InstructorRequestV1 request)
        {
            try
            {
                var instructor = new Instructor
                {
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Specialty = request.Specialty,
                    Email = request.Email,
                    IsActive = true,
                    IsDeleted = false
                };

                _context.Instructors.Add(instructor);
                _context.SaveChanges();

                return "Instructor registered successfully";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        [HttpGet]
        public List<InstructorResponseV1> GetAll()
        {
            var instructors = _context.Instructors
                .Where(x => x.IsDeleted == false)
                .ToList();

            var response = instructors.Select(instructor => new InstructorResponseV1
            {
                InstructorId = instructor.InstructorId,
                FirstName = instructor.FirstName,
                LastName = instructor.LastName,
                Specialty = instructor.Specialty,
                Email = instructor.Email,
                IsActive = instructor.IsActive
            }).ToList();

            return response;
        }

        [HttpGet("{id}")]
        public InstructorResponseV1 GetById(int id)
        {
            var instructor = _context.Instructors
                .FirstOrDefault(x => x.InstructorId == id && x.IsDeleted == false);

            if (instructor == null)
            {
                return null;
            }

            return new InstructorResponseV1
            {
                InstructorId = instructor.InstructorId,
                FirstName = instructor.FirstName,
                LastName = instructor.LastName,
                Specialty = instructor.Specialty,
                Email = instructor.Email,
                IsActive = instructor.IsActive
            };
        }
    }
}