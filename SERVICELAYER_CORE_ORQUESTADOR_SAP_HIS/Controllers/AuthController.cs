using Domain.Configuration;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace SERVICELAYERCORE_ORQUESTADORSAPDRIVIN.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IJwtTokenGenerator _tokenGenerator;
        private readonly WorkerAuth _workerAuth;
        private readonly ILogger<AuthController> _logger;
        private readonly JwtSettings _jwtSettings;

        public AuthController(
            IJwtTokenGenerator tokenGenerator,
            IOptions<WorkerAuth> workerAuth,
            IOptions<JwtSettings> jwtSettings,
            ILogger<AuthController> logger)
        {
            _tokenGenerator = tokenGenerator ?? throw new ArgumentNullException(nameof(tokenGenerator));
            _workerAuth = workerAuth?.Value ?? throw new ArgumentNullException(nameof(workerAuth));
            _jwtSettings = jwtSettings?.Value ?? throw new ArgumentNullException(nameof(jwtSettings));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            try
            
            {
                if (request == null || string.IsNullOrWhiteSpace(request.ClientId) || 
                    string.IsNullOrWhiteSpace(request.ClientSecret))
                {
                    return BadRequest(new { error = "ClientId y ClientSecret son requeridos" });
                }

                // Validar credenciales
                if (request.ClientId != _workerAuth.ClientId || 
                    request.ClientSecret != _workerAuth.ClientSecret)
                {
                    _logger.LogWarning("Intento de login fallido para ClientId: {ClientId}", request.ClientId);
                    return Unauthorized(new { error = "Credenciales inválidas" });
                }

                // Generar token
                var token = _tokenGenerator.GenerateToken(request.ClientId);
                var expiresAt = DateTime.Now.AddDays(_jwtSettings.ExpirationJWT);

                _logger.LogInformation("Login exitoso para ClientId: {ClientId}", request.ClientId);

                return Ok(new
                {
                    token = token,
                    tokenType = "Bearer",
                    expiresAt = expiresAt,
                    expiresIn = _jwtSettings.ExpirationJWT
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al procesar login");
                return StatusCode(500, new { error = "Error interno del servidor" });
            }
        }


        [HttpPost("loginTecnico")]
        public IActionResult LoginTecnico([FromBody] LoginRequest request)
        {
            try

            {
                if (request == null || string.IsNullOrWhiteSpace(request.ClientId) ||
                    string.IsNullOrWhiteSpace(request.ClientSecret))
                {
                    return BadRequest(new { error = "ClientId y ClientSecret son requeridos" });
                }

                // Validar credenciales
                if (request.ClientId != _workerAuth.ClientId ||
                    request.ClientSecret != _workerAuth.ClientSecret)
                {
                    _logger.LogWarning("Intento de login fallido para ClientId: {ClientId}", request.ClientId);
                    return Unauthorized(new { error = "Credenciales inválidas" });
                }

                // Generar token
                var token = _tokenGenerator.GenerateTokenTecnico(request.ClientId);
                //var expiresAt = DateTime.Now.AddDays(_jwtSettings.ExpirationJWT);

                _logger.LogInformation("Login exitoso para ClientId: {ClientId}", request.ClientId);

                return Ok(new
                {
                    token = token,
                    tokenType = "Bearer",
                    expiresAt = "Without expiration",
                    expiresIn = ""
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al procesar login");
                return StatusCode(500, new { error = "Error interno del servidor" });
            }
        }


    }




    public class LoginRequest
    {
        public string ClientId { get; set; } = string.Empty;
        public string ClientSecret { get; set; } = string.Empty;
    }
}
