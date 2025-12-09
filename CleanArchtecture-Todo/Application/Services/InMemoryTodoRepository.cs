using CleanArchtecture_Todo.Application.Interfaces;
using CleanArchtecture_Todo.Domain.Entities;
using CleanArchtecture_Todo.Domain.Enums;

namespace CleanArchtecture_Todo.Application.Services
{
    public class InMemoryTodoRepository : ITodoRepository
    {
        private readonly Dictionary<Guid, Todo> _todos = new();

        public InMemoryTodoRepository()
        {
            // Seed with sample data
            var todoId = Guid.NewGuid();
            var todo = new Todo(
                "Learn Clean Architecture",
                "test-user-123",
                "Study and implement Clean Architecture principles in .NET",
                PriorityLevel.High,
                DateTime.UtcNow.AddDays(7)
            );

            todo.AddItem("Read about Domain-Driven Design", "test-user-123");
            todo.AddItem("Implement repository pattern", "test-user-123");

            _todos[todo.Id] = todo;
        }

        public Task<Todo> AddAsync(Todo todo)
        {
            _todos[todo.Id] = todo;
            return Task.FromResult(todo);
        }

        public Task DeleteAsync(Guid id)
        {
            _todos.Remove(id);
            return Task.CompletedTask;
        }

        public Task<IEnumerable<Todo>> GetAllAsync()
        {
            return Task.FromResult(_todos.Values.AsEnumerable());
        }

        public Task<Todo?> GetByIdAsync(Guid id)
        {
            _todos.TryGetValue(id, out var todo);
            return Task.FromResult(todo);
        }

        public Task UpdateAsync(Todo todo)
        {
            _todos[todo.Id] = todo;
            return Task.CompletedTask;
        }
    }
}