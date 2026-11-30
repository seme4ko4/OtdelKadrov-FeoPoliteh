namespace OtdelKadrov.Models;

/// <summary>
/// Информация о текущей сессии авторизованного пользователя.
/// </summary>
public sealed class UserSession
{
    // Идентификатор пользователя в таблице Users
    public int Id { get; init; }

    // Логин для входа в систему
    public string Login { get; init; } = string.Empty;

    // Полное имя пользователя (отображается в шапке главного окна)
    public string FullName { get; init; } = string.Empty;

    // Роль пользователя в системе: "Admin" или "User"
    public string Role { get; init; } = "User";

    /// <summary>
    /// Возвращает true, если пользователь имеет права администратора (редактирование таблиц).
    /// </summary>
    public bool IsAdmin => string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Отображаемое название роли на русском языке.
    /// </summary>
    public string RoleDisplayName => IsAdmin ? "Администратор (полный доступ)" : "Пользователь (только просмотр)";
}
