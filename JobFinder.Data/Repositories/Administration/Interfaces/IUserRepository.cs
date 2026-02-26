using JobFinder.Entities.Admininstation.Models;

namespace JobFinder.Data.Repositories.Administration.Interfaces
{
    public interface IUserRepository
    {
        #region public methods

        Task<bool> UserExistsAsync(string email);
        Task<IEnumerable<DbUser>> GetUsersAsync();
        Task<DbUser> AddUserAsync(DbUser user);
        Task<DbUser> UpdateUserAsync(DbUser user);
        Task<bool> DeleteUserAsync(DbUser user);
        #endregion
    }
}
