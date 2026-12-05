using System.Text.Json;
using TodoApp.Dtos;
using TodoApp.Models;
using TodoApp.Repositories;

namespace TodoApp.Tests.Repositories;

public class JsonTodoItemRepositoryTests : IDisposable
{
    private readonly string _tempDir;
    private readonly string _filePath;
    private readonly JsonTodoItemRepository _repo;

    public JsonTodoItemRepositoryTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "TodoApp", Guid.NewGuid().ToString());
        Directory.CreateDirectory(_tempDir);
        _filePath = Path.Join(_tempDir, "todos.json");
        _repo = new(_filePath);
    }

    [Fact]
    public void Add_WhenFileDoesNotExist_CreatesFileAndAssignsId1()
    {
        // Arrange
        var dto = new CreateTodoItemDto("Buy oranges");

        // Act
        var created = _repo.Add(dto);

        var json = File.ReadAllText(_filePath);
        var existingTodos = JsonSerializer.Deserialize<List<TodoItem>>(json) ?? [];

        // Assert
        Assert.True(File.Exists(_filePath));
        Assert.Equivalent(created, existingTodos.Last());
        Assert.Equal(1, existingTodos.Last().Id);
    }

    [Fact]
    public void Add_WhenCreateTodoItemDtoIsNull_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _repo.Add(new CreateTodoItemDto(null!)));
    }

    [Fact]
    public void Add_WhenTodoItemsAlreadyExist_AppendsWithIncrementedId()
    {
        // Arrange
        var todos = new List<TodoItem>()
        {
            new(1, "Buy oranges"),
            new(5, "Walk the dog")
        };

        var json = JsonSerializer.Serialize(todos);

        File.WriteAllText(_filePath, json);

        // Act
        var created = _repo.Add(new CreateTodoItemDto("Mop the floor"));

        // Assert
        var existingJson = File.ReadAllText(_filePath);
        var existingTodos = JsonSerializer.Deserialize<List<TodoItem>>(existingJson) ?? [];

        Assert.Equal(3, existingTodos.Count);
        Assert.Equivalent(created, existingTodos.Last());
        Assert.Equal(6, created.Id);

    }

}
