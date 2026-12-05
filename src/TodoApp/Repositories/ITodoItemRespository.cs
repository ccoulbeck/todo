using TodoApp.Dtos;
using TodoApp.Models;

namespace TodoApp.Repositories;

public interface ITodoItemRepository
{
    TodoItem Add(CreateTodoItemDto item);
}
