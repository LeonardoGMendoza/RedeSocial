using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using RedeSocialPet.Infraestrutura.Data;
using RedeSocialPet.Domain.Entities;
using MediatR;
using RedeSocialPet.Application.DTOs.Commands.Users;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly IMediator _mediator;

    public AuthController(AppDbContext context, IConfiguration configuration, IMediator mediator)
    {
        _context = context;
        _configuration = configuration;
        _mediator = mediator;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Username);

            if (user == null)
                return Unauthorized(new { message = "Usuário não encontrado" });

            // Verificar a senha (usando BCrypt)
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return Unauthorized(new { message = "Senha incorreta" });

            // Atualizar último login (se você quiser adicionar essa propriedade)
            // user.LastLogin = DateTime.UtcNow;
            // _context.Users.Update(user);
            // await _context.SaveChangesAsync();

            var token = GenerateJwtToken(user);

            return Ok(new
            {
                token,
                user = new
                {
                    id = user.Id,
                    name = user.Name,
                    email = user.Email
                }
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro no login: {ex.Message}");
            Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            return StatusCode(500, new { message = "Erro interno no servidor", error = ex.Message });
        }
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        try
        {
            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
                return BadRequest(new { message = "Email já cadastrado" });

            // Use MediatR para criar o usuário
            var command = new CreateUserCommand(
                request.Name,
                request.Email,
                request.Password
            );

            var userId = await _mediator.Send(command);

            // Busque o usuário criado para gerar o token
            var user = await _context.Users.FindAsync(userId);

            var token = GenerateJwtToken(user);

            return Ok(new
            {
                token,
                user = new
                {
                    id = user.Id,
                    name = user.Name,
                    email = user.Email
                }
            });
        }
        catch (ArgumentNullException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro no registro: {ex.Message}");
            return StatusCode(500, new { message = "Erro ao criar conta", error = ex.Message });
        }
    }

    private string GenerateJwtToken(User user)
    {
        var jwtKey = _configuration["Jwt:Key"];
        var jwtExpiry = _configuration["Jwt:ExpiryInMinutes"];
        var jwtIssuer = _configuration["Jwt:Issuer"];
        var jwtAudience = _configuration["Jwt:Audience"];

        if (string.IsNullOrEmpty(jwtKey))
            throw new ArgumentNullException("Jwt:Key não configurado no appsettings.json");
        if (string.IsNullOrEmpty(jwtExpiry))
            throw new ArgumentNullException("Jwt:ExpiryInMinutes não configurado");
        if (string.IsNullOrEmpty(jwtIssuer))
            throw new ArgumentNullException("Jwt:Issuer não configurado");
        if (string.IsNullOrEmpty(jwtAudience))
            throw new ArgumentNullException("Jwt:Audience não configurado");

        var key = Encoding.ASCII.GetBytes(jwtKey);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email)
            }),
            Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtExpiry)),
            Issuer = jwtIssuer,
            Audience = jwtAudience,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class RegisterRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}