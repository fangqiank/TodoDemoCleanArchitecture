using CleanArchtecture_Todo.API.DTOs;
using CleanArchtecture_Todo.Application.Interfaces;
using CleanArchtecture_Todo.Domain.Entities;
using CleanArchtecture_Todo.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchtecture_Todo.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodosController : ControllerBase
    {
        private readonly ITodoRepository _todoRepository;

        public TodosController(ITodoRepository todoRepository)
        {
            _todoRepository = todoRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TodoDto>>> GetTodos()
        {
            var todos = await _todoRepository.GetAllAsync();
            var todoDtos = todos.Select(t => t.ToDto());
            return Ok(todoDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TodoDto>> GetTodo(Guid id)
        {
            var todo = await _todoRepository.GetByIdAsync(id);
            if (todo == null)
            {
                return NotFound();
            }

            return Ok(todo.ToDto());
        }

        [HttpPost]
        public async Task<ActionResult<TodoDto>> CreateTodo(CreateTodoRequest request)
        {
            var todo = new Todo(
                request.Title,
                request.OwnerId,
                request.Description,
                request.Priority,
                request.DueDate
            );

            await _todoRepository.AddAsync(todo);

            return CreatedAtAction(nameof(GetTodo), new { id = todo.Id }, todo.ToDto());
        }

        [HttpPost("{id}/items")]
        public async Task<ActionResult<TodoItemDto>> AddTodoItem(Guid id, AddTodoItemRequest request)
        {
            var todo = await _todoRepository.GetByIdAsync(id);
            if (todo == null)
            {
                return NotFound();
            }

            var item = todo.AddItem(request.Description, request.UserId);
            await _todoRepository.UpdateAsync(todo);

            return Ok(item.ToDto());
        }

        [HttpPost("{id}/complete")]
        public async Task<IActionResult> CompleteTodo(Guid id, CompleteTodoRequest request)
        {
            var todo = await _todoRepository.GetByIdAsync(id);
            if (todo == null)
            {
                return NotFound();
            }

            todo.Complete(request.UserId);
            await _todoRepository.UpdateAsync(todo);

            return NoContent();
        }

        [HttpPost("{id}/archive")]
        public async Task<IActionResult> ArchiveTodo(Guid id, ArchiveTodoRequest request)
        {
            var todo = await _todoRepository.GetByIdAsync(id);
            if (todo == null)
            {
                return NotFound();
            }

            todo.Archive(request.UserId);
            await _todoRepository.UpdateAsync(todo);

            return NoContent();
        }
    }

    public record CreateTodoRequest(
        string Title,
        string OwnerId,
        string? Description = null,
        PriorityLevel Priority = PriorityLevel.Medium,
        DateTime? DueDate = null
    );

    public record AddTodoItemRequest(
        string Description,
        string UserId
    );

    public record CompleteTodoRequest(
        string UserId
    );

    public record ArchiveTodoRequest(
        string UserId
    );
}