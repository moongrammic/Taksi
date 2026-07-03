using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using Taksi.Helpers;
using Taksi.Models;

namespace Taksi.Views;

public partial class CarsView : UserControl
{
    private int? _selectedId;

    public CarsView()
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
        Grid.ItemsSource = db.Cars.Include(c => c.Class).OrderBy(c => c.LicensePlate).ToList();
    }

    private void Grid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Grid.SelectedItem is not Car item)
            return;

        _selectedId = item.CarId;
        ClassBox.SelectedValue = item.ClassId;
        ModelBox.Text = item.Model;
        PlateBox.Text = item.LicensePlate;
        ColorBox.Text = item.Color;
        FleetBox.IsChecked = item.IsFleetCar;
    }

    private bool Validate(out Car car)
    {
        car = new Car
        {
            ClassId = ClassBox.SelectedValue is int classId ? classId : 0,
            Model = ModelBox.Text.Trim(),
            LicensePlate = PlateBox.Text.Trim(),
            Color = ColorBox.Text.Trim(),
            IsFleetCar = FleetBox.IsChecked == true
        };
        return car.ClassId > 0 && car.Model.Length > 0 && car.LicensePlate.Length > 0 && car.Color.Length > 0;
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (!Validate(out var car)) return;
        try
        {
            using var db = new TaksiContext();
            db.Cars.Add(car);
            db.SaveChanges();
            LoadData();
            Clear_Click(sender, e);
        }
        catch (Exception ex) { DbHelper.ShowError(ex, "добавлении"); }
    }

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedId is null || !Validate(out var car)) return;
        try
        {
            using var db = new TaksiContext();
            var item = db.Cars.Find(_selectedId);
            if (item is null) return;
            item.ClassId = car.ClassId;
            item.Model = car.Model;
            item.LicensePlate = car.LicensePlate;
            item.Color = car.Color;
            item.IsFleetCar = car.IsFleetCar;
            db.SaveChanges();
            LoadData();
        }
        catch (Exception ex) { DbHelper.ShowError(ex, "изменении"); }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedId is null) return;
        if (MessageBox.Show("Удалить автомобиль?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
            return;

        try
        {
            using var db = new TaksiContext();
            var item = db.Cars.Find(_selectedId);
            if (item is null) return;
            db.Cars.Remove(item);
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
        ModelBox.Clear();
        PlateBox.Clear();
        ColorBox.Clear();
        FleetBox.IsChecked = false;
    }
}
