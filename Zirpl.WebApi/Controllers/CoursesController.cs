using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Zirpl.Models.Courses;
using Zirpl.Services.Courses;


namespace Zirpl.WebApi.Controllers
{
    // those 2 following are named attributes 
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        [HttpGet]
        [Route("")]
        public Course[] GetList()
        {
            return new CourseService().GetCourseList(0,int.MaxValue);

        }
    }
}
