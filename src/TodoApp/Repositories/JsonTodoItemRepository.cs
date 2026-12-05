using System.Text.Json;
using TodoApp.Dtos;
using TodoApp.Models;

namespace TodoApp.Repositories;

public class JsonTodoItemRepository(string filePath) : ITodoItemRepository
{
    public TodoItem Add(CreateTodoItemDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        List<TodoItem> todos = [];

        if (File.Exists(filePath))
        {
            var existingJson = File.ReadAllText(filePath);

            todos = JsonSerializer.Deserialize<List<TodoItem>>(existingJson) ?? [];
        }

        int nextId = 1;

        if (todos.Count > 0)
        {
            nextId = todos.Max(t => t.Id) + 1;
        }

        var created = new TodoItem(nextId, dto.Title.Trim());

        todos.Add(created);

        var newJson = JsonSerializer.Serialize(todos);

        File.WriteAllText(filePath, newJson);

        return created;
    }
}
