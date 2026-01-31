using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Ziprl.Service.Courses;
using Zirpl.Models.Courses;
using Zirpl.WebApi.Models.Courses;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseService _courseService;
    private readonly IMapper _mapper;

    public CoursesController(ICourseService courseService, IMapper mapper)
    {
        _courseService = courseService;
        _mapper = mapper;
    }

    [HttpGet]
    public CourseDto[] GetList([FromQuery] GetCourseListRequest request)
    {
        var courses = _courseService.GetCourseList(
            request.Skip ?? 0,
            request.Take ?? 25,
            request.Search);

        return _mapper.Map<CourseDto[]>(courses);
    }

    [HttpGet("{courseId:int}")]
    public IActionResult Get(int courseId)
    {
        var course = _courseService.GetCourse(courseId);
        if (course == null) return NotFound();

        return Ok(_mapper.Map<CourseDto>(course));
    }

    [HttpPost]
    public IActionResult Add([FromBody] AddCourseRequest request)
    {
        var courseEntity = _mapper.Map<Course>(request);
        var id = _courseService.AddCourse(courseEntity);

        var course = _courseService.GetCourse(id);
        return CreatedAtAction(nameof(Get), new { courseId = id },
            _mapper.Map<CourseDto>(course));
    }

    [HttpDelete("{courseId:int}")]
    public IActionResult Delete(int courseId)
    {
        _courseService.DeleteCourse(courseId);
        return NoContent();
    }
}
