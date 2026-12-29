using System.Security.Claims;
using FCG_UsersDomain.Entity;
using FCG_UsersDomain.Interfaces;
using FCG_UsersDomain.Models.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FCG_UsersApi.Controllers;

/// <summary>
/// Dados do próprio usuário autenticado (qualquer perfil, não só Admin).
/// </summary>
[ApiController]
[Route("api/Users/me")]
[Authorize]
public class MeController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IUserProfileRepository _profileRepository;
    private readonly IUserActivityRepository _activityRepository;
    private readonly ILogger<MeController> _logger;

    public MeController(
        IUserService userService,
        IUserProfileRepository profileRepository,
        IUserActivityRepository activityRepository,
        ILogger<MeController> logger)
    {
        _userService = userService;
        _profileRepository = profileRepository;
        _activityRepository = activityRepository;
        _logger = logger;
    }

    /// <summary>
    /// Consulta os dados do usuário logado e o perfil estendido
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(MeResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get()
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var user = await _userService.GetByIdAsync(userId);
        var profile = await _profileRepository.GetByUserIdAsync(userId);

        return Ok(new MeResponse { User = user, Profile = ToResponse(profile) });
    }

    /// <summary>
    /// Atualiza o perfil estendido do usuário logado
    /// </summary>
    [HttpPut("profile")]
    [ProducesResponseType(typeof(ProfileResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        await _profileRepository.UpsertAsync(new UserProfile
        {
            UserId = userId,
            FavoriteGenres = request.FavoriteGenres,
            Preferences = request.Preferences
        });

        await RegistrarAtividadeAsync(userId, "profile_updated");

        var saved = await _profileRepository.GetByUserIdAsync(userId);

        return Ok(ToResponse(saved));
    }

    // O id do usuário vem do token (claim "sub"/NameIdentifier), nunca do corpo da requisição.
    private bool TryGetUserId(out int userId)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out userId);
    }

    private static ProfileResponse ToResponse(UserProfile? profile)
    {
        if (profile is null)
        {
            return new ProfileResponse();
        }

        return new ProfileResponse
        {
            FavoriteGenres = profile.FavoriteGenres,
            Preferences = profile.Preferences,
            UpdatedAt = profile.UpdatedAt
        };
    }

    // O histórico é secundário: se o Mongo falhar aqui, a atualização não falha junto.
    private async Task RegistrarAtividadeAsync(int userId, string tipo)
    {
        try
        {
            await _activityRepository.AddAsync(new UserActivity
            {
                UserId = userId,
                Type = tipo,
                At = DateTime.UtcNow,
                Details = new Dictionary<string, string>
                {
                    ["ip"] = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "desconhecido"
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Não foi possível registrar a atividade '{Tipo}' do usuário {UserId}", tipo, userId);
        }
    }
}