using EduEnroll.Application.DTOs;
using EduEnroll.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EduEnroll.Application.Commands;

public record LoginCommand(string Email, string Password) : IRequest<LoginResponse?>;


public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse?>
{
    private readonly IUserRepository _userRepository;
    private readonly IConfiguration _configuration;
    private readonly ILogger<LoginCommandHandler> _logger;

    public LoginCommandHandler(IUserRepository userRepository, IConfiguration configuration, ILogger<LoginCommandHandler> logger)
    {
        _userRepository = userRepository;
        _configuration = configuration;
        _logger = logger;

    }

    public async Task<LoginResponse?> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);

        if (user == null)
        {
            return null;
        }
        bool passwordIsCorrect = BCrypt.Net.BCrypt.Verify(request.Password.Trim(), user.PasswordHash.Trim());

        if (!passwordIsCorrect)
        {
            return null;
        }
        string token = GenerateJwtToken(user.Id, user.Email, user.Name);
        var expirationTime = DateTime.UtcNow.AddHours(24);

        return new LoginResponse(token, expirationTime, user.Name);
    }

    private string GenerateJwtToken(int userId, string email, string name)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"]!;
        var issuer = jwtSettings["Issuer"] ?? "EduEnroll";
        var audience = jwtSettings["Audience"] ?? "EduEnrollApi";

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),  
            new Claim(ClaimTypes.Email, email),                        
            new Claim(ClaimTypes.Name, name),                          
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) 
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(24),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
