using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentService.Models;
using System.Net;
using System.Threading.Tasks;

namespace StudentService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private static List<Enrollment> _enrollments = new List<Enrollment>();
        private int _next = 1;
        public EnrollmentsController(IHttpClientFactory clientFactory)
        {
            _httpClient = clientFactory.CreateClient();            
        }

        [HttpGet]
        public IActionResult GetAllEnrollments()
        {
            return Ok(_enrollments);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEnrollment(CreateEnrollmentDto dto)
        {
            var response = await _httpClient.GetAsync($"http://localhost:5021/api/Courses/{dto.CourseId}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return BadRequest($"There is no Course with Id: {dto.CourseId}");

            var course = await response.Content.ReadFromJsonAsync<CourseDto>();

            Enrollment enrollment = new Enrollment
            {
                Id = _next++,
                StudentId = dto.StudentId,
                StudentName = dto.StudentName,
                CourseId = dto.CourseId,
                CourseTitle = course.Title
            };

            _enrollments.Add(enrollment);
            return Ok(enrollment);

        }
    }
}
