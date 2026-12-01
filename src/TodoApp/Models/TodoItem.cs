using System.Text.Json.Serialization;

namespace TodoApp.Models;

public class TodoItem
{
    public int Id { get; init; }
    public string Title { get; private set; }

    public TodoItem(string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        
        Id = 0;
        Title = title.Trim();
    }

    [JsonConstructor]
    public TodoItem(int id, string title)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        
        Id = id;
        Title = title.Trim();
    }

    public void UpdateTitle(string newTitle)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newTitle);
        
        Title = newTitle.Trim();
    }
}
