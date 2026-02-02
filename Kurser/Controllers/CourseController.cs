using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;

public class CourseController : Controller
{
    private readonly CourseService _service = new();

    public IActionResult Index()
        => View(_service.GetAllCourses());

    public IActionResult Details(int id)
    {
        var course = _service.GetCourseById(id);
        if (course == null) return NotFound();
        return View(course);
    }
}
