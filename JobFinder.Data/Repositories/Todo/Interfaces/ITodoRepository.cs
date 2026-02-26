using JobFinder.Entities.Todos.DTOs;
using JobFinder.Entities.Todos.Models;

namespace JobFinder.Data.Repository.Todo.Interface
{
    public interface ITodoRepository
    {
        #region Methods Signatures

        /// <summary>
        /// Get all todo items from the database and return them as a list of TodoViewModel objects.
        /// </summary>
        /// <returns>List of Todos</returns>
        Task<List<DbTodoItem>> GetTodosAsync();
        /// <summary>
        /// Get a single todo item by its ID from the database and return it as a TodoViewModel object. If the item is not found, return null.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<DbTodoItem?> GetTodoByIdAsync(int id);
        /// <summary>
        /// Add a new todo item to the database using the provided TodoViewModel object. Return the added item as a TodoViewModel object, including any generated ID or other properties set by the database.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<DbTodoItem> AddTodoAsync(DbTodoItem model);
        /// <summary>
        /// Updates an existing to-do item with the values provided in the specified model asynchronously.
        /// </summary>
        /// <param name="model">The to-do item model containing updated values. Must represent a valid existing item; otherwise, the update
        /// may fail.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a view model of the updated
        /// to-do item.</returns>
        Task<DbTodoItem> UpdateTodoAsync(DbTodoItem model);
        /// <summary>
        /// Deletes the to-do item with the specified identifier asynchronously.
        /// </summary>
        /// <param name="id">The unique identifier of the to-do item to delete. Must be greater than zero.</param>
        /// <returns>A task that represents the asynchronous operation. The task result is <see langword="true"/> if the item was
        /// deleted successfully; otherwise, <see langword="false"/>.</returns>
        Task<bool> DeleteTodoAsync(DbTodoItem model);
        #endregion
    }
}
