using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Taksi.Helpers;
using Taksi.Models;

namespace Taksi.Views;

public partial class AdditionalServicesView : UserControl
{
    private int? _selectedId;

    public AdditionalServicesView()
    {
        InitializeComponent();
        LoadData();
    }

    private void UserControl_Loaded(object sender, RoutedEventArgs e) =>
        ViewAccess.SetButtonsEnabled(this, AddBtn, UpdateBtn, DeleteBtn);

    private void LoadData()
    {
        using var db = new TaksiContext();
        Grid.ItemsSource = db.AdditionalServices.OrderBy(s => s.ServiceName).ToList();
    }

    private void Grid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Grid.SelectedItem is not AdditionalService item)
            return;

        _selectedId = item.ServiceId;
        NameBox.Text = item.ServiceName;
        PriceBox.Text = item.Price.ToString(CultureInfo.InvariantCulture);
    }

    private bool TryParse(out string name, out decimal price)
    {
        name = NameBox.Text.Trim();
        price = 0;
        return name.Length > 0
               && decimal.TryParse(PriceBox.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out price);
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (!TryParse(out var name, out var price)) return;
        try
        {
            using var db = new TaksiContext();
            db.AdditionalServices.Add(new AdditionalService { ServiceName = name, Price = price });
            db.SaveChanges();
            LoadData();
            Clear_Click(sender, e);
        }
        catch (Exception ex) { DbHelper.ShowError(ex, "добавлении"); }
    }

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedId is null || !TryParse(out var name, out var price)) return;
        try
        {
            using var db = new TaksiContext();
            var item = db.AdditionalServices.Find(_selectedId);
            if (item is null) return;
            item.ServiceName = name;
            item.Price = price;
            db.SaveChanges();
            LoadData();
        }
        catch (Exception ex) { DbHelper.ShowError(ex, "изменении"); }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedId is null) return;
        if (MessageBox.Show("Удалить услугу?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
            return;

        try
        {
            using var db = new TaksiContext();
            var item = db.AdditionalServices.Find(_selectedId);
            if (item is null) return;
            db.AdditionalServices.Remove(item);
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
        NameBox.Clear();
        PriceBox.Clear();
    }
}
