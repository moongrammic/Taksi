using System.Windows;
using System.Windows.Controls;

namespace Taksi.Views;

public static class ViewAccess
{
    public static bool CanEdit(UserControl view) => view.Tag as bool? ?? true;

    public static void SetButtonsEnabled(UserControl view, params Button[] buttons)
    {
        var enabled = CanEdit(view);
        foreach (var button in buttons)
            button.IsEnabled = enabled;
    }
}
