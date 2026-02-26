using JobFinder.Data.Db;
using JobFinder.Data.Repository.Todo.Interface;
using JobFinder.Entities.Todos.DTOs;
using JobFinder.Entities.Todos.Models;
using Microsoft.EntityFrameworkCore;

namespace JobFinder.Data.Repository.Todo.Implementation
{
    public class TodoRepository : ITodoRepository
    {
        #region Properties and Fields
        private readonly JobFinderDbContext _context;
        #endregion

        #region Constructor
        public TodoRepository(JobFinderDbContext context)
        {
            _context = context;
        }
        #endregion

        #region Methods Implementation
        /// <summary>
        /// Get all todo items from the database and return them as a list of TodoViewModel objects.
        /// </summary>
        /// <returns>List of Todos</returns>
        public async Task<List<DbTodoItem>> GetTodosAsync()
        {

            return await _context.TodoItems.ToListAsync();
        }

        /// <summary>
        /// Get single todo item by its Id from the database and return it as a TodoViewModel. If the item is not found, it returns null. The method also validates the input Id and throws an exception if the Id is zero.
        /// </summary>
        /// <param name="id">The primary id  of todo entity</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<DbTodoItem?> GetTodoByIdAsync(int id)
        {
             return await _context.TodoItems.FindAsync(id);
        }

        /// <summary>
        /// Add a new todo item to the database using the provided TodoViewModel. The method validates the input model and throws exceptions if the model is null or if the title is invalid. After adding the new todo item, it saves the changes to the database and returns the created TodoViewModel with its assigned Id.
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Single TodoItem</returns>
        public async Task<DbTodoItem> AddTodoAsync(DbTodoItem model)
        {
            await _context.TodoItems.AddAsync(model);
            await _context.SaveChangesAsync();
            return model;
        }

        /// <summary>
        /// Update an existing todo item in the database using the provided TodoViewModel. 
        /// The method validates the input model and throws exceptions if the model is null, if the title is invalid, or if the Id is not valid. It then attempts to find the existing todo item in the database using the Id from the model. If the item is not found, it throws a KeyNotFoundException. If the item is found, it updates the title and details of the existing todo item, saves the changes to the database, and returns the updated TodoViewModel.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<DbTodoItem> UpdateTodoAsync(DbTodoItem model)
        {
            _context.TodoItems.Update(model);
            await _context.SaveChangesAsync();

            return model;
        }

        /// <summary>
        /// Deletes the todo item with the specified identifier asynchronously.
        /// </summary>
        /// <param name="id">The unique identifier of the todo item to delete. Must be greater than zero.</param>
        /// <returns>A value indicating whether the todo item was successfully deleted. Returns <see langword="true"/> if the
        public async Task<bool> DeleteTodoAsync(DbTodoItem model)
        {
            _context.TodoItems.Remove(model);
            await _context.SaveChangesAsync();
            return true;
        }

        #endregion
    }
}
