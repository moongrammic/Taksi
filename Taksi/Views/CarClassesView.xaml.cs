using System.Windows;
using System.Windows.Controls;
using Taksi.Helpers;
using Taksi.Models;

namespace Taksi.Views;

public partial class CarClassesView : UserControl
{
    private int? _selectedId;

    public CarClassesView()
    {
        InitializeComponent();
        LoadData();
    }

    private void UserControl_Loaded(object sender, RoutedEventArgs e) =>
        ViewAccess.SetButtonsEnabled(this, AddBtn, UpdateBtn, DeleteBtn);

    private void LoadData()
    {
        using var db = new TaksiContext();
        Grid.ItemsSource = db.CarClasses.OrderBy(c => c.ClassName).ToList();
    }

    private void Grid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Grid.SelectedItem is not CarClass item)
            return;

        _selectedId = item.ClassId;
        NameBox.Text = item.ClassName;
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            using var db = new TaksiContext();
            db.CarClasses.Add(new CarClass { ClassName = NameBox.Text.Trim() });
            db.SaveChanges();
            LoadData();
            Clear_Click(sender, e);
        }
        catch (Exception ex) { DbHelper.ShowError(ex, "добавлении"); }
    }

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedId is null) return;
        try
        {
            using var db = new TaksiContext();
            var item = db.CarClasses.Find(_selectedId);
            if (item is null) return;
            item.ClassName = NameBox.Text.Trim();
            db.SaveChanges();
            LoadData();
        }
        catch (Exception ex) { DbHelper.ShowError(ex, "изменении"); }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedId is null) return;
        if (MessageBox.Show("Удалить класс?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
            return;

        try
        {
            using var db = new TaksiContext();
            var item = db.CarClasses.Find(_selectedId);
            if (item is null) return;
            db.CarClasses.Remove(item);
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
    }
}
