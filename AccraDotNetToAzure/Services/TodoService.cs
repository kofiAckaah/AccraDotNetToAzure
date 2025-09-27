using AccraDotNetToAzure.Entities;
using AccraDotNetToAzure.Services.Interfaces;

using Microsoft.EntityFrameworkCore;

namespace AccraDotNetToAzure.Services
{
    public class TodoService : ITodoService
    {
        private readonly AppDbContext context;
        public TodoService(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<List<TodoItem>> GetAllItemsTodo()
        {
            return await context.TodoItems.ToListAsync();
        }

        public async Task<TodoItem> AddItemTodo(TodoItem item)
        {
            var newItem = await context.TodoItems.AddAsync(item);
            return newItem.Entity;
        }

        public async Task<TodoItem> EditItemTodo(TodoItem item)
        {
            var dbItem = await context.TodoItems.FindAsync(item.Id);
            if (dbItem == null)
                return item;

            dbItem.Title = item.Title;
            dbItem.Description = item.Description;
            dbItem.IsCompleted = item.IsCompleted;

            context.TodoItems.Update(dbItem);
            context.SaveChanges();

            return dbItem;
        }
    }
}
