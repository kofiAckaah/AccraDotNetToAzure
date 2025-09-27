using AccraDotNetToAzure.Entities;

namespace AccraDotNetToAzure.Services.Interfaces;

public interface ITodoService
{
    Task<TodoItem> AddItemTodo(TodoItem item);
    Task<TodoItem> EditItemTodo(TodoItem item);
    Task<List<TodoItem>> GetAllItemsTodo();
}
