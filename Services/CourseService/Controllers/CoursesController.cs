using Microsoft.AspNetCore.Mvc;
using CourseService.Models;
using CourseService.Repositories;

namespace CourseService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly JsonRepository<Course> _repo;

    public CoursesController(JsonRepository<Course> repo) => _repo = repo;

    [HttpGet]
    public IActionResult GetAll() => Ok(_repo.GetAll());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var course = _repo.GetById(id);
        return course is null ? NotFound($"Course {id} not found") : Ok(course);
    }

    [HttpPost]
    public IActionResult Create(Course course)
        => Ok(_repo.Create(course));

    [HttpPut("{id}")]
    public IActionResult Update(int id, Course course)
    {
        course.Id = id;
        return _repo.Update(course) ? Ok(course) : NotFound($"Course {id} not found");
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
        => _repo.Delete(id) ? Ok($"Course {id} deleted") : NotFound();
}