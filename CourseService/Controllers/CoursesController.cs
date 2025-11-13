using CourseService.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CourseService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        static List<Course> courses = new List<Course>
        {
            new Course{Id=1, Title="Microservices Architecture", Instructor="Dr.Allen", Credits = 4},
            new Course{Id=2, Title="Cloud Computing", Instructor="Prof. Smith", Credits = 3},
            new Course{Id=3, Title="Data Structures", Instructor="Dr.Lee", Credits = 4}
        };

        [HttpGet]
        public IActionResult GetAllCourses()
        {
            return Ok(courses);
        }

        [HttpGet("{id}")]
        public IActionResult GetAllCourses(int id)
        {
            Course course = courses.FirstOrDefault(c => c.Id == id);
            if (course == null)
            {
                return NotFound($"No course with id {id}");
            }
            return Ok(course);
        }
    }
}
