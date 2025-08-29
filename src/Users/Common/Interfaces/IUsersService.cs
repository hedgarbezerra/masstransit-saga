using SagaPattern.Users.Common.Entities;

namespace SagaPattern.Users.Common.Interfaces;

public interface IUsersService
{
    /// <summary>
    ///     Cria um novo usuário
    /// </summary>
    Task<ApplicationUser?> CreateUserAsync(string userName, string email, string password);

    /// <summary>
    ///     Busca um usuário por email
    /// </summary>
    Task<ApplicationUser?> GetUserByEmailAsync(string email);

    /// <summary>
    ///     Busca um usuário por ID
    /// </summary>
    Task<ApplicationUser?> GetUserByIdAsync(string userId);

    /// <summary>
    ///     Atualiza um usuário
    /// </summary>
    Task<bool> UpdateUserAsync(ApplicationUser user);

    /// <summary>
    ///     Remove um usuário
    /// </summary>
    Task<bool> DeleteUserAsync(string userId);

    /// <summary>
    ///     Lista todos os usuários
    /// </summary>
    Task<IEnumerable<ApplicationUser>> GetAllUsersAsync();
}