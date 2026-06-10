using StudentService.Repositories;

namespace StudentService.Models;

public class Student : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int CourseId { get; set; }
}