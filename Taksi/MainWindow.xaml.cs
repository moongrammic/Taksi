using System.Windows;
using System.Windows.Controls;
using Taksi.Services;
using Taksi.Views;

namespace Taksi;

public partial class MainWindow : Window
{
    private readonly List<MenuEntry> _menuEntries = [];

    public MainWindow()
    {
        InitializeComponent();
        UserText.Text = AuthService.DisplayName;
        RoleText.Text = AuthService.CurrentUser?.Position ?? string.Empty;
        BuildMenu();
    }

    private void BuildMenu()
    {
        _menuEntries.Clear();

        if (AuthService.IsAdmin)
        {
            AddMenu("Классы авто", () => new CarClassesView(), true);
            AddMenu("Тарифы", () => new TariffsView(), true);
            AddMenu("Автомобили", () => new CarsView(), true);
            AddMenu("Водители", () => new DriversView(), true);
            AddMenu("Сотрудники", () => new EmployeesView(), true);
            AddMenu("Пассажиры", () => new PassengersView(), true);
            AddMenu("Заказы", () => new OrdersView(), true);
            AddMenu("Доп. услуги", () => new AdditionalServicesView(), true);
            AddMenu("Смены", () => new DriverShiftsView(), true);
        }
        else if (AuthService.IsDispatcher)
        {
            AddMenu("Заказы", () => new OrdersView(), true);
            AddMenu("Пассажиры", () => new PassengersView(), true);
            AddMenu("Смены", () => new DriverShiftsView(), true);
            AddMenu("Автомобили", () => new CarsView(), false);
            AddMenu("Водители", () => new DriversView(), false);
            AddMenu("Доп. услуги", () => new AdditionalServicesView(), false);
            AddMenu("Классы авто", () => new CarClassesView(), false);
            AddMenu("Тарифы", () => new TariffsView(), false);
        }

        MenuList.ItemsSource = _menuEntries.Select(m => m.Title).ToList();
        if (_menuEntries.Count > 0)
            MenuList.SelectedIndex = 0;
    }

    private void AddMenu(string title, Func<UserControl> factory, bool canEdit)
    {
        _menuEntries.Add(new MenuEntry(title, factory, canEdit));
    }

    private void MenuList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (MenuList.SelectedIndex < 0 || MenuList.SelectedIndex >= _menuEntries.Count)
            return;

        var entry = _menuEntries[MenuList.SelectedIndex];
        var view = entry.CreateView();
        view.Tag = entry.CanEdit;
        ContentArea.Content = view;
    }

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        AuthService.Logout();
        var login = new LoginWindow();
        if (login.ShowDialog() == true)
        {
            UserText.Text = AuthService.DisplayName;
            RoleText.Text = AuthService.CurrentUser?.Position ?? string.Empty;
            BuildMenu();
        }
        else
        {
            Close();
        }
    }

    private sealed record MenuEntry(string Title, Func<UserControl> CreateView, bool CanEdit);
}
