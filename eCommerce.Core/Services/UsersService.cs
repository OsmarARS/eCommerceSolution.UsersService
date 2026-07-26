using AutoMapper;
using eCommerce.Core.DTO;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Core.ServiceContracts;

namespace eCommerce.Core.Services;

internal class UsersService(IUsersRepository usersRepository, IMapper mapper) : IUsersService
{
    public async Task<AuthenticationResponse?> Login(LoginRequest loginRequest)
    {
        ApplicationUser? user = await usersRepository.GetUserByEmailAndPassword(loginRequest.Email, loginRequest.Password);

        if (user == null ) return null;

        return mapper.Map<AuthenticationResponse>(user) with { Success = true, Token = "Token" };
    }

    public async Task<AuthenticationResponse?> Register(RegisterRequest registerRequest)
    {
        ApplicationUser user = mapper.Map<ApplicationUser>(registerRequest);

        ApplicationUser? registeredUser = await usersRepository.AddUser(user);

        if (registeredUser == null) return null;

        return mapper.Map<AuthenticationResponse>(registeredUser) with { Success = true, Token = "Token" };
    }
}
