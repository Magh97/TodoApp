using TodoApp.Application.DTOs.Auth;
using TodoApp.Application.Helpers;
using TodoApp.Application.Repositories;

namespace TodoApp.Application.Services;

public class AuthService
{
    private readonly IUserRepository _userRepository;
    private readonly JwtTokenService _jwtTokenService;

    public AuthService(IUserRepository userRepository, JwtTokenService jwtTokenService)
    {
        _userRepository = userRepository;
        _jwtTokenService = jwtTokenService;
    }

    public string HashPassword(string password)
    {
        return PasswordHasher.HashPassword(password);
    }

    public bool VerifyPassword(string password, string passwordHash)
    {
        return PasswordHasher.VerifyPassword(password, passwordHash);
    }

    public AuthResponseDto Register(RegisterDto registerDto)
    {
        if (IsEmailTaken(registerDto.Email))
        {
            throw new Exception("Email is already taken.");
        }

        var passwordHash = HashPassword(registerDto.Password);
        var user = new Domain.Entities.User
        {
            Id = Guid.NewGuid(),
            Email = registerDto.Email,
            Name = registerDto.UserName,
            PasswordHash = passwordHash
        };

        _userRepository.Add(user);

        return new AuthResponseDto
        {
            Token = _jwtTokenService.GenerateToken(user),
            Expiration = DateTime.UtcNow.AddMinutes(_jwtTokenService.ExpirationMinutes)
        };
    }

    public AuthResponseDto Login(LoginDto loginDto)
    {
        var user = _userRepository.GetByEmail(loginDto.Email);
        if (user == null || !VerifyPassword(loginDto.Password, user.PasswordHash))
        {
            throw new Exception("Invalid email or password.");
        }

        return new AuthResponseDto
        {
            Token = _jwtTokenService.GenerateToken(user),
            Expiration = DateTime.UtcNow.AddMinutes(_jwtTokenService.ExpirationMinutes)
        };
    }

    private bool IsEmailTaken(string email)
    {
        var user = _userRepository.GetByEmail(email);
        return user != null;
    }

}