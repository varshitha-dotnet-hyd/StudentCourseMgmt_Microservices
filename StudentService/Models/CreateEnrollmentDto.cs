namespace StudentService.Models
{
    public class CreateEnrollmentDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int CourseId { get; set; }
    }
}
