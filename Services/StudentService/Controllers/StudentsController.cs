using Microsoft.AspNetCore.Mvc;
using StudentService.Models;
using StudentService.Repositories;

namespace StudentService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly JsonRepository<Student> _repo;

    public StudentsController(JsonRepository<Student> repo) => _repo = repo;

    [HttpGet]
    public IActionResult GetAll() => Ok(_repo.GetAll());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var student = _repo.GetById(id);
        return student is null ? NotFound($"Student {id} not found") : Ok(student);
    }

    [HttpPost]
    public IActionResult Create(Student student)
        => Ok(_repo.Create(student));

    [HttpPut("{id}")]
    public IActionResult Update(int id, Student student)
    {
        student.Id = id;
        return _repo.Update(student) ? Ok(student) : NotFound($"Student {id} not found");
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
        => _repo.Delete(id) ? Ok($"Student {id} deleted") : NotFound();
}