using JobFinder.Entities.Admininstation.DTOs.Request;
using JobFinder.Entities.Admininstation.DTOs.Respons;

namespace JobFinder.Business.Administration.Interfaces
{
    public interface IAuthService
    {
        Task<RegisterRespons> RegisterUserAsync(RegisterViewModel model);
    }
}
