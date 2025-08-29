using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using SagaPattern.Users.Common.Entities;
using SagaPattern.Users.Common.Interfaces;

namespace SagaPattern.Users.Core.Implementations;

public class UsersService : IUsersService
{
    private readonly ILogger<UsersService> _logger;
    private readonly UserManager<ApplicationUser> _userManager;

    public UsersService(UserManager<ApplicationUser> userManager, ILogger<UsersService> logger)
    {
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<ApplicationUser?> CreateUserAsync(string userName, string email, string password)
    {
        try
        {
            var user = new ApplicationUser
            {
                UserName = userName,
                Email = email,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                _logger.LogInformation("Usuário criado com sucesso: {Email}", email);
                return user;
            }

            _logger.LogError("Falha ao criar usuário {Email}: {Errors}", email,
                string.Join(", ", result.Errors.Select(e => e.Description)));
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar usuário {Email}", email);
            return null;
        }
    }

    public async Task<ApplicationUser?> GetUserByEmailAsync(string email)
    {
        try
        {
            var user = await _userManager.FindByEmailAsync(email);
            return user;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar usuário por email {Email}", email);
            return null;
        }
    }

    public async Task<ApplicationUser?> GetUserByIdAsync(string userId)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(userId);
            return user;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar usuário por ID {UserId}", userId);
            return null;
        }
    }

    public async Task<bool> UpdateUserAsync(ApplicationUser user)
    {
        try
        {
            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                _logger.LogInformation("Usuário atualizado com sucesso: {Email}", user.Email);
                return true;
            }

            _logger.LogError("Falha ao atualizar usuário {Email}: {Errors}", user.Email,
                string.Join(", ", result.Errors.Select(e => e.Description)));
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar usuário {Email}", user.Email);
            return false;
        }
    }

    public async Task<bool> DeleteUserAsync(string userId)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                _logger.LogWarning("Usuário não encontrado para exclusão: {UserId}", userId);
                return false;
            }

            var result = await _userManager.DeleteAsync(user);

            if (result.Succeeded)
            {
                _logger.LogInformation("Usuário excluído com sucesso: {Email}", user.Email);
                return true;
            }

            _logger.LogError("Falha ao excluir usuário {Email}: {Errors}", user.Email,
                string.Join(", ", result.Errors.Select(e => e.Description)));
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao excluir usuário {UserId}", userId);
            return false;
        }
    }

    public async Task<IEnumerable<ApplicationUser>> GetAllUsersAsync()
    {
        try
        {
            var users = _userManager.Users.ToList();
            return users;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao listar usuários");
            return Enumerable.Empty<ApplicationUser>();
        }
    }
}