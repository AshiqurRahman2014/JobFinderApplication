using AutoMapper;
using JobFinder.Business.Administration.Interfaces;
using JobFinder.Common.Constants;
using JobFinder.Data.Repositories.Administration.Interfaces;
using JobFinder.Entities.Admininstation.DTOs.Request;
using JobFinder.Entities.Admininstation.DTOs.Respons;
using JobFinder.Entities.Admininstation.Models;


namespace JobFinder.Business.Administration.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        public AuthService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<RegisterRespons> RegisterUserAsync(RegisterViewModel model)
        {
           if(model == null)
                throw new ArgumentNullException("model");

            //Check if user same email is already exists
            var existingUser = await _userRepository.UserExistsAsync(model.Email);

            if(existingUser)
                throw new InvalidOperationException(AppMessage.EmailExists);

            //Create new user entity
            var user = _mapper.Map<DbUser>(model);

            //Save the user to the database
            var result = await _userRepository.AddUserAsync(user);
            return _mapper.Map<RegisterRespons>(result);
        }

    }
}
