using AuRideShare.Api.Models;
using AuRideShare.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace AuRideShare.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IBrugerRepository _brugerRepository;
    private readonly IPasswordHasher<Bruger> _passwordHasher;
    private readonly IConfiguration _configuration;
    private readonly IEmailSender _emailSender;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IBrugerRepository brugerRepository,
        IPasswordHasher<Bruger> passwordHasher,
        IConfiguration configuration,
        IEmailSender emailSender,
        ILogger<AuthController> logger)
    {
        _brugerRepository = brugerRepository;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
        _emailSender = emailSender;
        _logger = logger;
    }

    [HttpPost("login")]
    [EnableRateLimiting("auth")]
    public ActionResult<LoginResponse> Login(LoginRequest request)
    {
        var bruger = _brugerRepository.HentPaaEmail(request.Email);
        if (bruger is null || string.IsNullOrWhiteSpace(bruger.PasswordHash))
        {
            return Unauthorized("Forkert email eller password.");
        }

        if (!bruger.EmailConfirmed)
        {
            return Unauthorized("Bekræft din email, før du logger ind.");
        }

        var passwordResult = _passwordHasher.VerifyHashedPassword(
            bruger,
            bruger.PasswordHash,
            request.Password);

        if (passwordResult == PasswordVerificationResult.Failed)
        {
            return Unauthorized("Forkert email eller password.");
        }

        return Ok(new LoginResponse(CreateToken(bruger), bruger));
    }

    [HttpPost("confirm-email")]
    [EnableRateLimiting("email-confirmation")]
    public IActionResult ConfirmEmail(ConfirmEmailRequest request)
    {
        if (request.UserId <= 0 || string.IsNullOrWhiteSpace(request.Token))
        {
            return BadRequest("Bekræftelseslinket er ugyldigt.");
        }

        var bruger = _brugerRepository.HentPaaId(request.UserId);
        if (bruger is null)
        {
            return BadRequest("Bekræftelseslinket er ugyldigt.");
        }

        if (bruger.EmailConfirmed)
        {
            return Ok("Emailadressen er allerede bekræftet.");
        }

        if (bruger.EmailConfirmationTokenExpires is null ||
            bruger.EmailConfirmationTokenExpires <= DateTime.UtcNow ||
            string.IsNullOrWhiteSpace(bruger.EmailConfirmationTokenHash))
        {
            return StatusCode(
                StatusCodes.Status410Gone,
                "Bekræftelseslinket er udløbet.");
        }

        var tokenHash = EmailConfirmationService.HashToken(request.Token);
        var storedHash = Encoding.UTF8.GetBytes(bruger.EmailConfirmationTokenHash);
        var receivedHash = Encoding.UTF8.GetBytes(tokenHash);
        if (storedHash.Length != receivedHash.Length ||
            !CryptographicOperations.FixedTimeEquals(storedHash, receivedHash))
        {
            return NotFound("Bekræftelseslinket er ugyldigt.");
        }

        bruger.EmailConfirmed = true;
        bruger.EmailConfirmationTokenHash = null;
        bruger.EmailConfirmationTokenExpires = null;
        _brugerRepository.Opdater(bruger);

        return Ok("Emailadressen er bekræftet.");
    }

    [HttpPost("resend-confirmation")]
    [HttpPost("resend-confirmation-email")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> ResendConfirmation(
        ResendConfirmationRequest request,
        CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();
        if (!string.IsNullOrWhiteSpace(email))
        {
            var bruger = _brugerRepository.HentPaaEmail(email);
            if (bruger is not null && !bruger.EmailConfirmed)
            {
                var confirmationToken = EmailConfirmationService.CreateToken();
                bruger.EmailConfirmationTokenHash = confirmationToken.Hash;
                bruger.EmailConfirmationTokenExpires = confirmationToken.Expires;
                _brugerRepository.Opdater(bruger);

                var frontendUrl = _configuration["FRONTEND_URL"]
                    ?? "https://au-rideshare-frontend.onrender.com";
                var confirmationUrl =
                    $"{frontendUrl.TrimEnd('/')}/confirm-email" +
                    $"?userId={bruger.Id}" +
                    $"&token={Uri.EscapeDataString(confirmationToken.Token)}";

                try
                {
                    await _emailSender.SendEmailConfirmationAsync(
                        bruger.Email,
                        confirmationUrl,
                        cancellationToken);
                }
                catch (Exception exception) when (
                    exception is InvalidOperationException ||
                    exception is HttpRequestException)
                {
                    _logger.LogError(
                        exception,
                        "Aktiveringsmailen kunne ikke gensendes til bruger {Email}.",
                        bruger.Email);
                    return StatusCode(
                        StatusCodes.Status502BadGateway,
                        "Aktiveringsmailen kunne ikke sendes.");
                }
            }
        }

        return Ok("Hvis brugeren findes og mangler bekræftelse, er anmodningen modtaget.");
    }

    private string CreateToken(Bruger bruger)
    {
        var key = _configuration["Jwt:Key"]!;
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, bruger.Id.ToString()),
            new Claim(ClaimTypes.Name, bruger.Navn),
            new Claim(ClaimTypes.Email, bruger.Email),
            new Claim(ClaimTypes.Role, bruger.ErChauffoer ? "Chauffeur" : "Passager")
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public record LoginRequest(string Email, string Password);
public record LoginResponse(string Token, Bruger User);
public record ConfirmEmailRequest(int UserId, string Token);
public record ResendConfirmationRequest(string Email);