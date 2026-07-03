using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using Taksi.Helpers;
using Taksi.Models;

namespace Taksi.Views;

public partial class DriverShiftsView : UserControl
{
    private int? _selectedId;

    public DriverShiftsView()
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
        DriverBox.ItemsSource = db.Drivers
            .Where(d => d.IsActive != false)
            .OrderBy(d => d.LastName)
            .Select(d => new LookupItem(d.DriverId, $"{d.LastName} {d.FirstName}"))
            .ToList();
        DriverBox.DisplayMemberPath = nameof(LookupItem.Name);
        DriverBox.SelectedValuePath = nameof(LookupItem.Id);

        CarBox.ItemsSource = db.Cars
            .OrderBy(c => c.LicensePlate)
            .Select(c => new LookupItem(c.CarId, $"{c.LicensePlate} ({c.Model})"))
            .ToList();
        CarBox.DisplayMemberPath = nameof(LookupItem.Name);
        CarBox.SelectedValuePath = nameof(LookupItem.Id);
    }

    private void LoadData()
    {
        using var db = new TaksiContext();
        Grid.ItemsSource = db.DriverShifts
            .Include(s => s.Driver)
            .Include(s => s.Car)
            .OrderByDescending(s => s.StartTime)
            .ToList();
    }

    private void Grid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Grid.SelectedItem is not DriverShift item)
            return;

        _selectedId = item.ShiftId;
        DriverBox.SelectedValue = item.DriverId;
        CarBox.SelectedValue = item.CarId;
        StartDate.SelectedDate = item.StartTime.Date;
        EndDate.SelectedDate = item.EndTime?.Date;
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (DriverBox.SelectedValue is not int driverId || CarBox.SelectedValue is not int carId)
            return;

        try
        {
            using var db = new TaksiContext();
            db.DriverShifts.Add(new DriverShift
            {
                DriverId = driverId,
                CarId = carId,
                StartTime = StartDate.SelectedDate ?? DateTime.Now,
                EndTime = EndDate.SelectedDate
            });
            db.SaveChanges();
            LoadData();
            Clear_Click(sender, e);
        }
        catch (Exception ex) { DbHelper.ShowError(ex, "открытии смены"); }
    }

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedId is null) return;
        if (DriverBox.SelectedValue is not int driverId || CarBox.SelectedValue is not int carId)
            return;

        try
        {
            using var db = new TaksiContext();
            var item = db.DriverShifts.Find(_selectedId);
            if (item is null) return;
            item.DriverId = driverId;
            item.CarId = carId;
            if (StartDate.SelectedDate.HasValue)
                item.StartTime = StartDate.SelectedDate.Value;
            item.EndTime = EndDate.SelectedDate ?? DateTime.Now;
            db.SaveChanges();
            LoadData();
        }
        catch (Exception ex) { DbHelper.ShowError(ex, "изменении смены"); }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedId is null) return;
        if (MessageBox.Show("Удалить смену?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
            return;

        try
        {
            using var db = new TaksiContext();
            var item = db.DriverShifts.Find(_selectedId);
            if (item is null) return;
            db.DriverShifts.Remove(item);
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
        DriverBox.SelectedIndex = -1;
        CarBox.SelectedIndex = -1;
        StartDate.SelectedDate = DateTime.Today;
        EndDate.SelectedDate = null;
    }

    private sealed record LookupItem(int Id, string Name);
}
