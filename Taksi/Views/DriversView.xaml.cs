using System.Windows;
using System.Windows.Controls;
using Taksi.Helpers;
using Taksi.Models;

namespace Taksi.Views;

public partial class DriversView : UserControl
{
    private int? _selectedId;

    public DriversView()
    {
        InitializeComponent();
        LoadData();
    }

    private void UserControl_Loaded(object sender, RoutedEventArgs e) =>
        ViewAccess.SetButtonsEnabled(this, AddBtn, UpdateBtn, DeleteBtn);

    private void LoadData()
    {
        using var db = new TaksiContext();
        Grid.ItemsSource = db.Drivers.OrderBy(d => d.LastName).ThenBy(d => d.FirstName).ToList();
    }

    private void Grid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Grid.SelectedItem is not Driver item)
            return;

        _selectedId = item.DriverId;
        FirstNameBox.Text = item.FirstName;
        LastNameBox.Text = item.LastName;
        PhoneBox.Text = item.Phone;
        LicenseBox.Text = item.LicenseNumber;
        ActiveBox.IsChecked = item.IsActive ?? true;
    }

    private bool Validate(out Driver driver)
    {
        driver = new Driver
        {
            FirstName = FirstNameBox.Text.Trim(),
            LastName = LastNameBox.Text.Trim(),
            Phone = PhoneBox.Text.Trim(),
            LicenseNumber = LicenseBox.Text.Trim(),
            IsActive = ActiveBox.IsChecked == true
        };
        return driver.FirstName.Length > 0 && driver.LastName.Length > 0
               && driver.Phone.Length > 0 && driver.LicenseNumber.Length > 0;
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (!Validate(out var driver)) return;
        try
        {
            using var db = new TaksiContext();
            db.Drivers.Add(driver);
            db.SaveChanges();
            LoadData();
            Clear_Click(sender, e);
        }
        catch (Exception ex) { DbHelper.ShowError(ex, "добавлении"); }
    }

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedId is null || !Validate(out var driver)) return;
        try
        {
            using var db = new TaksiContext();
            var item = db.Drivers.Find(_selectedId);
            if (item is null) return;
            item.FirstName = driver.FirstName;
            item.LastName = driver.LastName;
            item.Phone = driver.Phone;
            item.LicenseNumber = driver.LicenseNumber;
            item.IsActive = driver.IsActive;
            db.SaveChanges();
            LoadData();
        }
        catch (Exception ex) { DbHelper.ShowError(ex, "изменении"); }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedId is null) return;
        if (MessageBox.Show("Удалить водителя?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
            return;

        try
        {
            using var db = new TaksiContext();
            var item = db.Drivers.Find(_selectedId);
            if (item is null) return;
            db.Drivers.Remove(item);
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
        PhoneBox.Clear();
        LicenseBox.Clear();
        ActiveBox.IsChecked = true;
    }
}
