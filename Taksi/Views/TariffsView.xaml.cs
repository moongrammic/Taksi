using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using Taksi.Helpers;
using Taksi.Models;

namespace Taksi.Views;

public partial class TariffsView : UserControl
{
    private int? _selectedId;

    public TariffsView()
    {
        InitializeComponent();
        LoadLookups();
        LoadData();
    }

    private void UserControl_Loaded(object sender, RoutedEventArgs e) =>
        ViewAccess.SetButtonsEnabled(this, AddBtn, UpdateBtn, DeleteBtn);

    private void LoadLookups()
    {
        using var db = new TaksiContext();
        ClassBox.ItemsSource = db.CarClasses.OrderBy(c => c.ClassName).ToList();
    }

    private void LoadData()
    {
        using var db = new TaksiContext();
        Grid.ItemsSource = db.Tariffs.Include(t => t.Class).OrderBy(t => t.Class.ClassName).ToList();
    }

    private void Grid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Grid.SelectedItem is not Tariff item)
            return;

        _selectedId = item.TariffId;
        ClassBox.SelectedValue = item.ClassId;
        BaseBox.Text = item.BasePrice.ToString(CultureInfo.InvariantCulture);
        KmBox.Text = item.PricePerKm.ToString(CultureInfo.InvariantCulture);
        MinBox.Text = item.PricePerMinute.ToString(CultureInfo.InvariantCulture);
    }

    private bool TryParse(out decimal basePrice, out decimal km, out decimal min)
    {
        basePrice = km = min = 0;
        return decimal.TryParse(BaseBox.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out basePrice)
            && decimal.TryParse(KmBox.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out km)
            && decimal.TryParse(MinBox.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out min)
            && ClassBox.SelectedValue is int;
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (!TryParse(out var basePrice, out var km, out var min)) return;
        try
        {
            using var db = new TaksiContext();
            db.Tariffs.Add(new Tariff
            {
                ClassId = (int)ClassBox.SelectedValue,
                BasePrice = basePrice,
                PricePerKm = km,
                PricePerMinute = min
            });
            db.SaveChanges();
            LoadData();
            Clear_Click(sender, e);
        }
        catch (Exception ex) { DbHelper.ShowError(ex, "добавлении"); }
    }

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedId is null || !TryParse(out var basePrice, out var km, out var min)) return;
        try
        {
            using var db = new TaksiContext();
            var item = db.Tariffs.Find(_selectedId);
            if (item is null) return;
            item.ClassId = (int)ClassBox.SelectedValue;
            item.BasePrice = basePrice;
            item.PricePerKm = km;
            item.PricePerMinute = min;
            db.SaveChanges();
            LoadData();
        }
        catch (Exception ex) { DbHelper.ShowError(ex, "изменении"); }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedId is null) return;
        if (MessageBox.Show("Удалить тариф?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
            return;

        try
        {
            using var db = new TaksiContext();
            var item = db.Tariffs.Find(_selectedId);
            if (item is null) return;
            db.Tariffs.Remove(item);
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
        ClassBox.SelectedIndex = -1;
        BaseBox.Clear();
        KmBox.Clear();
        MinBox.Clear();
    }
}
