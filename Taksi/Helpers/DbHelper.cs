using System.Windows;
using Microsoft.EntityFrameworkCore;

namespace Taksi.Helpers;

public static class DbHelper
{
    public static void ShowError(Exception ex, string action)
    {
        var message = ex.InnerException?.Message ?? ex.Message;
        MessageBox.Show($"Ошибка при {action}:\n{message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
