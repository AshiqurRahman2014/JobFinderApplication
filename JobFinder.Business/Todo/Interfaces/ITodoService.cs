using JobFinder.Entities.Todos.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobFinder.Business.Todo.Interfaces
{
    public interface ITodoService
    {
        #region Method Signatures
        Task<List<TodoViewModel>> GetTodosAsync();
        Task<TodoViewModel?> GetTodoByIdAsync(int id);
        Task<TodoViewModel> AddTodoAsync(TodoViewModel model);
        Task<TodoViewModel> UpdateTodoAsync(TodoViewModel model);
        Task<bool> DeleteTodoAsync(int id);
        #endregion
    }
}
