using System.ComponentModel.DataAnnotations;
using Zirpl.Models.Courses;

namespace Zirpl.WebApi.Models.Courses
{
    public class AddCourseRequest
    {
        [Required]
        public string Name { get; set; }
        public string Department { get; set; }
        public string Code { get; set; }
        public Professor ProfessorFirstName { get; set; }
        public Professor ProfessorLastName { get; set; }

    }
}
