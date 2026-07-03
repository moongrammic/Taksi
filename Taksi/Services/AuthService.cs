using Taksi.Models;

namespace Taksi.Services;

public static class AuthService
{
    public static Employee? CurrentUser { get; private set; }

    public static bool IsAdmin => CurrentUser?.Position == "Администратор";

    public static bool IsDispatcher => CurrentUser?.Position == "Диспетчер";

    public static string DisplayName =>
        CurrentUser is null ? string.Empty : $"{CurrentUser.FirstName} {CurrentUser.LastName}";

    public static bool Login(string login, string password)
    {
        using var db = new TaksiContext();
        var employee = db.Employees.FirstOrDefault(e => e.Login == login);
        if (employee is null)
            return false;

        if (!VerifyPassword(password, employee.PasswordHash))
            return false;

        CurrentUser = employee;
        return true;
    }

    public static void Logout() => CurrentUser = null;

    private static bool VerifyPassword(string password, string storedHash) =>
        string.Equals(password, storedHash, StringComparison.Ordinal);
}
