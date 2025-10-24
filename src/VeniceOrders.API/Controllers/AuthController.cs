using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using VeniceOrders.Application.Common;
using VeniceOrders.Application.DTOs;
using VeniceOrders.Infrastructure.Services;

namespace VeniceOrders.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Consumes(MediaTypeNames.Application.Json)]
public sealed class AuthController(IJwtService jwtService) : ControllerBase
{
    /// <summary>
    /// Realiza autenticação e gera token JWT
    /// </summary>
    /// <param name="request">Credenciais de login</param>
    /// <returns>Token JWT válido por 2 horas</returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResult<LoginResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResult<LoginResponse>), StatusCodes.Status401Unauthorized)]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (!jwtService.ValidateCredentials(request.Username, request.Password))
        {
            return Unauthorized(ApiResult<LoginResponse>.FailureResult(
                "Credenciais inválidas",
                new List<ErrorDetail>
                {
                    new ErrorDetail { Code = "AUTH_001", Message = "Usuário ou senha incorretos" }
                }
            ));
        }

        var token = jwtService.GenerateToken(request.Username, Guid.NewGuid().ToString());
        var response = new LoginResponse
        {
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddHours(2)
        };

        return Ok(ApiResult<LoginResponse>.SuccessResult(response, "Login realizado com sucesso"));
    }
}