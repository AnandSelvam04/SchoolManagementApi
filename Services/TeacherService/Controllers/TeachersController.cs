using Microsoft.AspNetCore.Mvc;
using TeacherService.Models;
using TeacherService.Repositories;

namespace TeacherService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeachersController : ControllerBase
{
    private readonly JsonRepository<Teacher> _repo;

    public TeachersController(JsonRepository<Teacher> repo) => _repo = repo;

    [HttpGet]
    public IActionResult GetAll() => Ok(_repo.GetAll());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var teacher = _repo.GetById(id);
        return teacher is null ? NotFound($"Teacher {id} not found") : Ok(teacher);
    }

    [HttpPost]
    public IActionResult Create(Teacher teacher)
        => Ok(_repo.Create(teacher));

    [HttpPut("{id}")]
    public IActionResult Update(int id, Teacher teacher)
    {
        teacher.Id = id;
        return _repo.Update(teacher) ? Ok(teacher) : NotFound($"Teacher {id} not found");
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
        => _repo.Delete(id) ? Ok($"Teacher {id} deleted") : NotFound();
}