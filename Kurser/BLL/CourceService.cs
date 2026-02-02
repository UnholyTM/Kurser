using Kurser.DAL;
using Kurser.Models;

public class CourseService
{
    private readonly CourseRepository _repo = new();

    public List<ModelCourse> GetAllCourses()
        => _repo.GetAll();

    public ModelCourse? GetCourseById(int id)
        => id <= 0 ? null : _repo.GetById(id);
}
