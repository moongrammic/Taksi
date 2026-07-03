using System.Windows;
using System.Windows.Controls;
using Taksi.Helpers;
using Taksi.Models;

namespace Taksi.Views;

public partial class EmployeesView : UserControl
{
    private int? _selectedId;

    public EmployeesView()
    {
        InitializeComponent();
        PositionBox.ItemsSource = new[] { "Администратор", "Диспетчер" };
        LoadData();
    }

    private void LoadData()
    {
        using var db = new TaksiContext();
        Grid.ItemsSource = db.Employees.OrderBy(e => e.LastName).ToList();
    }

    private void Grid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Grid.SelectedItem is not Employee item)
            return;

        _selectedId = item.EmployeeId;
        FirstNameBox.Text = item.FirstName;
        LastNameBox.Text = item.LastName;
        PositionBox.SelectedItem = item.Position;
        LoginBox.Text = item.Login;
        PasswordBox.Clear();
    }

    private bool Validate(out Employee employee, bool requirePassword)
    {
        employee = new Employee
        {
            FirstName = FirstNameBox.Text.Trim(),
            LastName = LastNameBox.Text.Trim(),
            Position = PositionBox.SelectedItem as string ?? string.Empty,
            Login = LoginBox.Text.Trim(),
            PasswordHash = PasswordBox.Password
        };

        if (employee.FirstName.Length == 0 || employee.LastName.Length == 0
            || employee.Position.Length == 0 || employee.Login.Length == 0)
            return false;

        if (requirePassword && employee.PasswordHash.Length == 0)
        {
            MessageBox.Show("Введите пароль.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        return true;
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (!Validate(out var employee, requirePassword: true)) return;
        try
        {
            using var db = new TaksiContext();
            db.Employees.Add(employee);
            db.SaveChanges();
            LoadData();
            Clear_Click(sender, e);
        }
        catch (Exception ex) { DbHelper.ShowError(ex, "добавлении"); }
    }

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedId is null || !Validate(out var employee, requirePassword: false)) return;
        try
        {
            using var db = new TaksiContext();
            var item = db.Employees.Find(_selectedId);
            if (item is null) return;
            item.FirstName = employee.FirstName;
            item.LastName = employee.LastName;
            item.Position = employee.Position;
            item.Login = employee.Login;
            if (employee.PasswordHash.Length > 0)
                item.PasswordHash = employee.PasswordHash;
            db.SaveChanges();
            LoadData();
        }
        catch (Exception ex) { DbHelper.ShowError(ex, "изменении"); }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedId is null) return;
        if (MessageBox.Show("Удалить сотрудника?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
            return;

        try
        {
            using var db = new TaksiContext();
            var item = db.Employees.Find(_selectedId);
            if (item is null) return;
            db.Employees.Remove(item);
            db.SaveChanges();
            LoadData();
            Clear_Click(sender, e);
        }
        catch (Exception ex) { DbHelper.ShowError(ex, "удалении"); }
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        _selectedId = null;
        Grid.SelectedItem = null;
        FirstNameBox.Clear();
        LastNameBox.Clear();
        PositionBox.SelectedIndex = -1;
        LoginBox.Clear();
        PasswordBox.Clear();
    }
}
