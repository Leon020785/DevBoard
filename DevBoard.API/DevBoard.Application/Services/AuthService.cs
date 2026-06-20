using DevBoard.Application.DTOs;
using DevBoard.Application.Interfaces;
using DevBoard.Domain.Entities;
using DevBoard.Domain.Enums;
using System.Security.Cryptography.X509Certificates;
namespace DevBoard.Application.Services {

    // IUserRepository to save and finde user in database 
    // IPasswordHash to hash and verify password
    // ITokenService to generat JWT Token

    public class AuthService : IAuthService
    {

        //fields
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;

        //Constructor
        public AuthService(IUserRepository userRepository, IPasswordHasher passwordHasher, ITokenService tokenService)
        {


            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        //methods
        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            if(await _userRepository.ExistsAsync(dto.Email))
            {
                throw new Exception("Email is already in use");
            }

            // step 3 Hash the Password
            var passwordHash = _passwordHasher.Hash(dto.Password);

            // step 4 if there are no user we do´one.
            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = passwordHash,
                Role = UserRole.Member,
                CreatedAt = DateTime.UtcNow
            };

            // step 5 save the user and generate a token and refresh then save it.
            await _userRepository.SaveAsync (user);
            var accessToken = _tokenService.GenerateAccessToken (user);
            var refreshToken = _tokenService.GenerateRefreshToken();



            // last step return the result 

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                Name = dto.Name,
                UserId = user.Id

            };

        }

        public async Task<AuthResponseDto> LoginAsync (LoginDto dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);
            if (user == null) 
            { 
                throw new Exception("Invalid email or password");
            }

            if(!_passwordHasher.Verify(dto.Password, user.PasswordHash))
            {
                throw new Exception("Invalid email or password");
            }

            var accessToken = _tokenService.GenerateAccessToken(user);
            var refreshToken = _tokenService.GenerateRefreshToken();

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                UserId = user.Id

            };


       }

        public async Task<AuthResponseDto> RefreshTokenAsync (string refreshToken)
        {
            throw new NotImplementedException();


            
        }


    }

}
