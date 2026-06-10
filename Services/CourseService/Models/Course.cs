using CourseService.Repositories;

namespace CourseService.Models;

public class Course : IEntity
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int TeacherId { get; set; }
}