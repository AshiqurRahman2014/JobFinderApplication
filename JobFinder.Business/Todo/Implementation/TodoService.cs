using JobFinder.Business.Todo.Interfaces;
using JobFinder.Data.Repository.Todo.Interface;
using JobFinder.Entities.Todos.DTOs;
using JobFinder.Entities.Todos.Models;

namespace JobFinder.Business.Todo.Implementation
{
    public class TodoService : ITodoService
    {
        private readonly ITodoRepository _todoRepository;
        public TodoService(ITodoRepository todoRepository)
        {
            _todoRepository = todoRepository;
        }

        #region Methods Implementation
        /// <summary>
        /// Get all todo items from the database and return them as a list of TodoViewModel objects.
        /// </summary>
        /// <returns>List of Todos</returns>
        public async Task<List<TodoViewModel>> GetTodosAsync()
        {
            var todos = await _todoRepository.GetTodosAsync();
            return todos.Select(t => new TodoViewModel

            {
                Id = t.Id,
                Title = t.Title,
                Details = t.Details
            }).ToList();
        }

        /// <summary>
        /// Get single todo item by its Id from the database and return it as a TodoViewModel. If the item is not found, it returns null. The method also validates the input Id and throws an exception if the Id is zero.
        /// </summary>
        /// <param name="id">The primary id  of todo entity</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<TodoViewModel?> GetTodoByIdAsync(int id)
        {
            if (id == 0)
                throw new ArgumentException("Id cannot be zero.", nameof(id));

            var todo = await _todoRepository.GetTodoByIdAsync(id);
            if (todo == null)
            { return null; }

            return new TodoViewModel
            {
                Id = todo.Id,
                Title = todo.Title,
                Details = todo.Details ?? ""
            };
        }

        /// <summary>
        /// Add a new todo item to the database using the provided TodoViewModel. The method validates the input model and throws exceptions if the model is null or if the title is invalid. After adding the new todo item, it saves the changes to the database and returns the created TodoViewModel with its assigned Id.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        public async Task<TodoViewModel> AddTodoAsync(TodoViewModel model)
        {
            if (model is null)
            {
                throw new ArgumentNullException(nameof(model), "TodoViewModel cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(model.Title))
                throw new ArgumentException("Title cannot be null or whitespace.", nameof(model.Title));


            var todo = new DbTodoItem
            {
                Title = model.Title,
                Details = model.Details
            };
            var createTodo = await _todoRepository.AddTodoAsync(todo);
            if(createTodo == null)
                throw new InvalidOperationException("Failed to create todo item.");
            return new TodoViewModel
            {
                Id = todo.Id,
                Title = todo.Title,
                Details = todo.Details
            };
        }

        /// <summary>
        /// Update an existing todo item in the database using the provided TodoViewModel. 
        /// The method validates the input model and throws exceptions if the model is null, if the title is invalid, or if the Id is not valid. It then attempts to find the existing todo item in the database using the Id from the model. If the item is not found, it throws a KeyNotFoundException. If the item is found, it updates the title and details of the existing todo item, saves the changes to the database, and returns the updated TodoViewModel.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="KeyNotFoundException"></exception>
        public async Task<TodoViewModel> UpdateTodoAsync(TodoViewModel model)
        {
            if (model is null)
            {
                throw new ArgumentNullException(nameof(model), "TodoViewModel cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(model.Title))
                throw new ArgumentException("Title cannot be null or whitespace.", nameof(model.Title));
            if (model.Id <= 0)
                throw new ArgumentException("Id must be greater then zero.", nameof(model.Id));

            var todo = await _todoRepository.GetTodoByIdAsync(model.Id);
            if (todo == null)
                throw new KeyNotFoundException($"Todo item with Id {model.Id} not found.");

            todo.Title = model.Title;
            todo.Details = model.Details;

            var updateTodo = await _todoRepository.UpdateTodoAsync(todo);

            return new TodoViewModel
            {
                Id = todo.Id,
                Title = todo.Title,
                Details = todo.Details
            };
        }

        /// <summary>
        /// Deletes the todo item with the specified identifier asynchronously.
        /// </summary>
        /// <param name="id">The unique identifier of the todo item to delete. Must be greater than zero.</param>
        /// <returns>A value indicating whether the todo item was successfully deleted. Returns <see langword="true"/> if the
        /// item was deleted; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="ArgumentException">Thrown if <paramref name="id"/> is less than or equal to zero.</exception>
        /// <exception cref="KeyNotFoundException">Thrown if no todo item with the specified <paramref name="id"/> exists.</exception>
        public async Task<bool> DeleteTodoAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater then zero.", nameof(id));
            var todo = await _todoRepository.GetTodoByIdAsync(id);

            if (todo == null)
                throw new KeyNotFoundException($"Todo item with Id {id} not found.");

            return await _todoRepository.DeleteTodoAsync(todo);
        }
        #endregion
    }
}
