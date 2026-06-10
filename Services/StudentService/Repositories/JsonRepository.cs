using System.Text.Json;

namespace StudentService.Repositories;

public class JsonRepository<T> where T : class, IEntity
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options = new() { WriteIndented = true };

    public JsonRepository(string filePath)
    {
        _filePath = filePath;
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        if (!File.Exists(_filePath))
            File.WriteAllText(_filePath, "[]");
    }

    private List<T> ReadAll()
    {
        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<T>>(json) ?? new();
    }

    private void WriteAll(List<T> data)
        => File.WriteAllText(_filePath, JsonSerializer.Serialize(data, _options));

    public List<T> GetAll() => ReadAll();

    public T? GetById(int id) => ReadAll().FirstOrDefault(x => x.Id == id);

    public T Create(T entity)
    {
        var list = ReadAll();
        entity.Id = list.Any() ? list.Max(x => x.Id) + 1 : 1;
        list.Add(entity);
        WriteAll(list);
        return entity;
    }

    public bool Update(T entity)
    {
        var list = ReadAll();
        var index = list.FindIndex(x => x.Id == entity.Id);
        if (index == -1) return false;
        list[index] = entity;
        WriteAll(list);
        return true;
    }

    public bool Delete(int id)
    {
        var list = ReadAll();
        var item = list.FirstOrDefault(x => x.Id == id);
        if (item == null) return false;
        list.Remove(item);
        WriteAll(list);
        return true;
    }
}