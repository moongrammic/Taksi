using System.Windows;
using System.Windows.Controls;
using Taksi.Helpers;
using Taksi.Models;

namespace Taksi.Views;

public partial class PassengersView : UserControl
{
    private int? _selectedId;

    public PassengersView()
    {
        InitializeComponent();
        LoadData();
    }

    private void UserControl_Loaded(object sender, RoutedEventArgs e) =>
        ViewAccess.SetButtonsEnabled(this, AddBtn, UpdateBtn, DeleteBtn);

    private void LoadData()
    {
        using var db = new TaksiContext();
        Grid.ItemsSource = db.Passengers.OrderBy(p => p.Phone).ToList();
    }

    private void Grid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Grid.SelectedItem is not Passenger item)
            return;

        _selectedId = item.PassengerId;
        PhoneBox.Text = item.Phone;
        NameBox.Text = item.PassengerName ?? string.Empty;
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        var phone = PhoneBox.Text.Trim();
        if (phone.Length == 0) return;

        try
        {
            using var db = new TaksiContext();
            db.Passengers.Add(new Passenger
            {
                Phone = phone,
                PassengerName = string.IsNullOrWhiteSpace(NameBox.Text) ? null : NameBox.Text.Trim()
            });
            db.SaveChanges();
            LoadData();
            Clear_Click(sender, e);
        }
        catch (Exception ex) { DbHelper.ShowError(ex, "добавлении"); }
    }

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedId is null) return;
        var phone = PhoneBox.Text.Trim();
        if (phone.Length == 0) return;

        try
        {
            using var db = new TaksiContext();
            var item = db.Passengers.Find(_selectedId);
            if (item is null) return;
            item.Phone = phone;
            item.PassengerName = string.IsNullOrWhiteSpace(NameBox.Text) ? null : NameBox.Text.Trim();
            db.SaveChanges();
            LoadData();
        }
        catch (Exception ex) { DbHelper.ShowError(ex, "изменении"); }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedId is null) return;
        if (MessageBox.Show("Удалить пассажира?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
            return;

        try
        {
            using var db = new TaksiContext();
            var item = db.Passengers.Find(_selectedId);
            if (item is null) return;
            db.Passengers.Remove(item);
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
        PhoneBox.Clear();
        NameBox.Clear();
    }
}
