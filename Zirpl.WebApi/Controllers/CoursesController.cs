using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ziprl.Service.Courses;
using Zirpl.Models.Courses;
using Zirpl.Services.Courses;
using Zirpl.WebApi.Models.Courses;


namespace Zirpl.WebApi.Controllers
{
    // those 2 following are named attributes 
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private ICourseService _courseService;
        private IMapper _mapper;
        public CoursesController(CourseService courseService, IMapper mapper)
        {
            _courseService = courseService;
            _mapper = mapper;
        }

        public CourseService CourseService { get; }

        [HttpGet]
        [Route("")]
        public CourseDto[] GetList([FromQuery]GetCourseListRequest request)
        {
            var courses = _courseService.GetCourseList(request.Skip ?? 0, request.Take ?? 25, request.Search);
            var courseDtos = _mapper.Map<CourseDto[]>(courses);

            return courseDtos;
        }
        //Course? GetCourse(int id);
        [HttpGet]
        [Route("{courseId:int}")]
        public IActionResult Get([FromRoute]int courseId)
        {
            var course = _courseService.GetCourse(courseId);
            if (course == null)
            {
                return NotFound();
            }
            var courseDto = _mapper.Map<IActionResult>(course);

            return Ok(courseDto);
        }

        //int AddCourse(Course contact);
        [HttpPost]
        public IActionResult Add([FromBody] AddCourseRequest request) 
        {
            var courseEntity = _mapper.Map<Course>(request);

            var id = _courseService.AddCourse(courseEntity);
            var course = _courseService.GetCourse(id);
            var courseDto = _mapper.Map<CourseDto>(course);

            return CreatedAtAction(nameof(Get), new { courseId = id }, courseDto);
        }

        //void DeleteCourse(int id);
        [HttpDelete("{id}")]
        
        public void Delete([FromRoute] int courseId)
        {
            _courseService.DeleteCourse(courseId);
        }


    }
}
