using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using Taksi.Helpers;
using Taksi.Models;
using Taksi.Services;

namespace Taksi.Views;

public partial class OrdersView : UserControl
{
    private int? _selectedId;
    private List<AdditionalService> _allServices = [];

    private static readonly string[] OrderStatuses =
        ["Новый", "Назначен", "Выполняется", "Выполнен", "Отменен"];

    private static readonly string[] PaymentTypes = ["Наличные", "Перевод"];
    private static readonly string[] PaymentStatuses = ["Ожидает оплаты", "Оплачено"];

    public OrdersView()
    {
        InitializeComponent();
        StatusBox.ItemsSource = OrderStatuses;
        PaymentTypeBox.ItemsSource = PaymentTypes;
        PaymentStatusBox.ItemsSource = PaymentStatuses;
        LoadLookups();
        LoadData();
        UpdatePassengerModeUi();
    }

    private void UserControl_Loaded(object sender, RoutedEventArgs e) =>
        ViewAccess.SetButtonsEnabled(this, AddBtn, UpdateBtn, DeleteBtn);

    private void PassengerMode_Changed(object sender, RoutedEventArgs e) =>
        UpdatePassengerModeUi();

    private void UpdatePassengerModeUi()
    {
        if (PassengerBox is null || NewPassengerPanel is null)
            return;

        var isNew = NewPassengerRadio.IsChecked == true;
        PassengerBox.Visibility = isNew ? Visibility.Collapsed : Visibility.Visible;
        NewPassengerPanel.Visibility = isNew ? Visibility.Visible : Visibility.Collapsed;
    }

    private void LoadLookups()
    {
        using var db = new TaksiContext();

        PassengerBox.ItemsSource = db.Passengers
            .OrderBy(p => p.Phone)
            .Select(p => new LookupItem(p.PassengerId, FormatPassenger(p.Phone, p.PassengerName)))
            .ToList();
        PassengerBox.DisplayMemberPath = nameof(LookupItem.Name);
        PassengerBox.SelectedValuePath = nameof(LookupItem.Id);

        DriverBox.ItemsSource = db.Drivers
            .Where(d => d.IsActive != false)
            .OrderBy(d => d.LastName)
            .Select(d => new LookupItem(d.DriverId, $"{d.LastName} {d.FirstName}"))
            .ToList();
        DriverBox.DisplayMemberPath = nameof(LookupItem.Name);
        DriverBox.SelectedValuePath = nameof(LookupItem.Id);

        _allServices = db.AdditionalServices.OrderBy(s => s.ServiceName).ToList();
        ServicesList.ItemsSource = _allServices;
    }

    private void LoadData()
    {
        using var db = new TaksiContext();
        Grid.ItemsSource = db.Orders
            .Include(o => o.Passenger)
            .Include(o => o.Driver)
            .Include(o => o.Services)
            .OrderByDescending(o => o.OrderDate)
            .ToList();
    }

    private void Grid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Grid.SelectedItem is not Order item)
            return;

        _selectedId = item.OrderId;
        ExistingPassengerRadio.IsChecked = true;
        PassengerBox.SelectedValue = item.PassengerId;
        NewPassengerPhoneBox.Text = item.Passenger.Phone;
        NewPassengerNameBox.Text = item.Passenger.PassengerName ?? string.Empty;
        DriverBox.SelectedValue = item.DriverId;
        StatusBox.SelectedItem = item.OrderStatus;
        FromBox.Text = item.AddressFrom;
        ToBox.Text = item.AddressTo;
        AmountBox.Text = item.TotalAmount.ToString(CultureInfo.InvariantCulture);
        PaymentTypeBox.SelectedItem = item.PaymentType;
        PaymentStatusBox.SelectedItem = item.PaymentStatus;

        ServicesList.SelectedItems.Clear();
        foreach (var service in _allServices.Where(s => item.Services.Any(os => os.ServiceId == s.ServiceId)))
            ServicesList.SelectedItems.Add(service);
    }

    private bool TryBuildOrderFields(out int? driverId, out string status,
        out decimal amount, out string? paymentType, out string? paymentStatus)
    {
        driverId = DriverBox.SelectedValue is int d ? d : null;
        status = StatusBox.SelectedItem as string ?? "Новый";
        paymentType = PaymentTypeBox.SelectedItem as string;
        paymentStatus = PaymentStatusBox.SelectedItem as string ?? "Ожидает оплаты";
        amount = 0;

        if (FromBox.Text.Trim().Length == 0 || ToBox.Text.Trim().Length == 0)
        {
            MessageBox.Show("Укажите адреса отправления и назначения.", "Проверка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (!decimal.TryParse(AmountBox.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out amount))
        {
            MessageBox.Show("Укажите корректную сумму заказа.", "Проверка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        return true;
    }

    private bool TryResolvePassengerId(TaksiContext db, out int passengerId)
    {
        passengerId = 0;

        if (ExistingPassengerRadio.IsChecked == true)
        {
            if (PassengerBox.SelectedValue is not int selectedId)
            {
                MessageBox.Show("Выберите пассажира из списка.", "Проверка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            passengerId = selectedId;
            return true;
        }

        var phone = NewPassengerPhoneBox.Text.Trim();
        if (phone.Length == 0)
        {
            MessageBox.Show("Укажите телефон нового пассажира.", "Проверка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        var name = NewPassengerNameBox.Text.Trim();
        var existing = db.Passengers.FirstOrDefault(p => p.Phone == phone);
        if (existing is not null)
        {
            if (!string.IsNullOrWhiteSpace(name))
                existing.PassengerName = name;
            passengerId = existing.PassengerId;
            return true;
        }

        var passenger = new Passenger
        {
            Phone = phone,
            PassengerName = string.IsNullOrWhiteSpace(name) ? null : name
        };
        db.Passengers.Add(passenger);
        db.SaveChanges();
        passengerId = passenger.PassengerId;
        LoadLookups();
        return true;
    }

    private List<AdditionalService> GetSelectedServices() =>
        ServicesList.SelectedItems.Cast<AdditionalService>().ToList();

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (!TryBuildOrderFields(out var driverId, out var status, out var amount, out var paymentType, out var paymentStatus))
            return;

        if (AuthService.CurrentUser is null)
            return;

        try
        {
            using var db = new TaksiContext();
            if (!TryResolvePassengerId(db, out var passengerId))
                return;

            var order = new Order
            {
                DispatcherId = AuthService.CurrentUser.EmployeeId,
                PassengerId = passengerId,
                DriverId = driverId,
                AddressFrom = FromBox.Text.Trim(),
                AddressTo = ToBox.Text.Trim(),
                OrderStatus = status,
                PaymentType = paymentType,
                PaymentStatus = paymentStatus,
                TotalAmount = amount,
                OrderDate = DateTime.Now
            };

            var serviceIds = GetSelectedServices().Select(s => s.ServiceId).ToList();
            foreach (var service in db.AdditionalServices.Where(s => serviceIds.Contains(s.ServiceId)))
                order.Services.Add(service);

            db.Orders.Add(order);
            db.SaveChanges();

            db.OrderStatusHistories.Add(new OrderStatusHistory
            {
                OrderId = order.OrderId,
                Status = status,
                ChangedAt = DateTime.Now
            });
            db.SaveChanges();

            LoadData();
            Clear_Click(sender, e);
        }
        catch (Exception ex) { DbHelper.ShowError(ex, "добавлении заказа"); }
    }

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedId is null || !TryBuildOrderFields(out var driverId, out var status, out var amount, out var paymentType, out var paymentStatus))
            return;

        try
        {
            using var db = new TaksiContext();
            if (!TryResolvePassengerId(db, out var passengerId))
                return;

            var order = db.Orders
                .Include(o => o.Services)
                .FirstOrDefault(o => o.OrderId == _selectedId);
            if (order is null) return;

            var oldStatus = order.OrderStatus;
            order.PassengerId = passengerId;
            order.DriverId = driverId;
            order.AddressFrom = FromBox.Text.Trim();
            order.AddressTo = ToBox.Text.Trim();
            order.OrderStatus = status;
            order.PaymentType = paymentType;
            order.PaymentStatus = paymentStatus;
            order.TotalAmount = amount;

            order.Services.Clear();
            var serviceIds = GetSelectedServices().Select(s => s.ServiceId).ToList();
            foreach (var service in db.AdditionalServices.Where(s => serviceIds.Contains(s.ServiceId)))
                order.Services.Add(service);

            if (!string.Equals(oldStatus, status, StringComparison.Ordinal))
            {
                db.OrderStatusHistories.Add(new OrderStatusHistory
                {
                    OrderId = order.OrderId,
                    Status = status,
                    ChangedAt = DateTime.Now
                });
            }

            db.SaveChanges();
            LoadData();
        }
        catch (Exception ex) { DbHelper.ShowError(ex, "изменении заказа"); }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedId is null) return;
        if (MessageBox.Show("Удалить заказ?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
            return;

        try
        {
            using var db = new TaksiContext();
            var order = db.Orders.Find(_selectedId);
            if (order is null) return;
            db.Orders.Remove(order);
            db.SaveChanges();
            LoadData();
            Clear_Click(sender, e);
        }
        catch (Exception ex) { DbHelper.ShowError(ex, "удалении заказа"); }
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        _selectedId = null;
        Grid.SelectedItem = null;
        ExistingPassengerRadio.IsChecked = true;
        PassengerBox.SelectedIndex = -1;
        NewPassengerPhoneBox.Clear();
        NewPassengerNameBox.Clear();
        DriverBox.SelectedIndex = -1;
        StatusBox.SelectedItem = "Новый";
        PaymentTypeBox.SelectedIndex = -1;
        PaymentStatusBox.SelectedItem = "Ожидает оплаты";
        FromBox.Clear();
        ToBox.Clear();
        AmountBox.Clear();
        ServicesList.SelectedItems.Clear();
    }

    private void Refresh_Click(object sender, RoutedEventArgs e) => LoadData();

    private static string FormatPassenger(string phone, string? name) =>
        string.IsNullOrWhiteSpace(name) ? phone : $"{phone} — {name}";

    private sealed record LookupItem(int Id, string Name);
}
