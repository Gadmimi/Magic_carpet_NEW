using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Interfaces.Models;
using Interfaces.Services;
using Magic_carpet.Models;

namespace Magic_carpet.ViewModels
{
    public class SeatSlotModel : INotifyPropertyChanged
    {
        public int IdSeats { get; set; }
        public int RowNumber { get; set; }
        public string ColumnLetter { get; set; }
        public string SeatLabel { get; set; }
        public string FullSeatText { get; set; }
        public string ClassType { get; set; }
        public decimal ExtraFee { get; set; }
        public bool HasExtraFee => ExtraFee > 0;
        public bool IsAvailable { get; set; }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(); }
        }

        public string PriceBadgeText => ExtraFee > 0 ? $"+{ExtraFee:N0} ₽" : "Без доплаты";

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }

    public class SeatRowModel
    {
        public int RowNumber { get; set; }
        public ObservableCollection<SeatSlotModel> LeftSeats { get; set; } = new ObservableCollection<SeatSlotModel>();
        public ObservableCollection<SeatSlotModel> RightSeats { get; set; } = new ObservableCollection<SeatSlotModel>();
    }

    public class BuyTicketViewModel : INotifyPropertyChanged
    {
        private readonly IFlightService _flightService;
        private readonly Action _closeAction;

        public FlightItemModel Flight { get; }
        public int PassengersCount { get; private set; }
        public string SelectedTariffName { get; private set; }
        public decimal TariffMultiplier { get; }

        public PaymentController Payment { get; } = new PaymentController();

        public ObservableCollection<SeatRowModel> CabinRows { get; } = new ObservableCollection<SeatRowModel>();
        public ObservableCollection<UserDTO> Users { get; } = new ObservableCollection<UserDTO>();

        private UserDTO _selectedUser;
        public UserDTO SelectedUser
        {
            get => _selectedUser;
            set
            {
                _selectedUser = value;
                OnPropertyChanged();
                RecalculatePrice();
            }
        }

        private bool _isSelectSeatEnabled;
        public bool IsSelectSeatEnabled
        {
            get => _isSelectSeatEnabled;
            set
            {
                _isSelectSeatEnabled = value;
                if (!_isSelectSeatEnabled)
                {
                    ClearSeatSelection();
                }
                OnPropertyChanged();
                RecalculatePrice();
            }
        }

        private SeatSlotModel _selectedSeat;
        public SeatSlotModel SelectedSeat
        {
            get => _selectedSeat;
            set
            {
                if (_selectedSeat != null)
                    _selectedSeat.IsSelected = false;

                _selectedSeat = value;

                if (_selectedSeat != null)
                    _selectedSeat.IsSelected = true;

                OnPropertyChanged();
                RecalculatePrice();
            }
        }

        private string _lastName;
        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(); UpdateOrderSummary(); }
        }

        private string _firstName;
        public string FirstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(); UpdateOrderSummary(); }
        }

        private string _patronymic;
        public string Patronymic
        {
            get => _patronymic;
            set { _patronymic = value; OnPropertyChanged(); UpdateOrderSummary(); }
        }

        public string PassengerFullName => string.Join(" ",
            new[] { LastName?.Trim(), FirstName?.Trim(), Patronymic?.Trim() }
                .Where(s => !string.IsNullOrWhiteSpace(s)));

        private string _passportData;
        public string PassportData
        {
            get => _passportData;
            set { _passportData = value; OnPropertyChanged(); UpdateOrderSummary(); }
        }

        private decimal _seatExtraFeeTotal;
        public decimal SeatExtraFeeTotal
        {
            get => _seatExtraFeeTotal;
            set { _seatExtraFeeTotal = value; OnPropertyChanged(); }
        }

        private decimal _discountAmount;
        public decimal DiscountAmount
        {
            get => _discountAmount;
            set { _discountAmount = value; OnPropertyChanged(); }
        }

        private decimal _finalPrice;
        public decimal FinalPrice
        {
            get => _finalPrice;
            set { _finalPrice = value; OnPropertyChanged(); UpdateOrderSummary(); }
        }

        private string _statusMessage;
        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        private string _orderSummaryText;
        public string OrderSummaryText
        {
            get => _orderSummaryText;
            set { _orderSummaryText = value; OnPropertyChanged(); }
        }

        public RelayCommand SelectSeatCommand { get; }
        public RelayCommand ConfirmAndPayCommand { get; }

        public BuyTicketViewModel(
            IFlightService flightService,
            FlightItemModel flight,
            int passengersCount,
            string selectedTariffName,
            decimal tariffMultiplier,
            Action closeAction)
        {
            _flightService = flightService ?? throw new ArgumentNullException(nameof(flightService));
            Flight = flight ?? throw new ArgumentNullException(nameof(flight));
            PassengersCount = Math.Max(1, passengersCount);
            SelectedTariffName = string.IsNullOrWhiteSpace(selectedTariffName) ? "Эконом" : selectedTariffName;
            TariffMultiplier = tariffMultiplier <= 0 ? 1m : tariffMultiplier;
            _closeAction = closeAction;

            SelectSeatCommand = new RelayCommand(obj =>
            {
                if (obj is SeatSlotModel slot && slot.IsAvailable)
                {
                    SelectedSeat = slot;
                }
            });

            ConfirmAndPayCommand = new RelayCommand(obj => ConfirmAndPay());

            LoadUsersAndCabin();
            RecalculatePrice();
        }

        private void ClearSeatSelection()
        {
            foreach (var row in CabinRows)
            {
                foreach (var s in row.LeftSeats) s.IsSelected = false;
                foreach (var s in row.RightSeats) s.IsSelected = false;
            }
            _selectedSeat = null;
            OnPropertyChanged(nameof(SelectedSeat));
        }

        private bool IsSeatAllowedForTariff(string classType)
        {
            if (string.IsNullOrWhiteSpace(classType))
                return true;

            string normalizedClass = classType.Trim().ToLowerInvariant();
            string normalizedTariff = SelectedTariffName.Trim().ToLowerInvariant();

            if (normalizedTariff.Contains("эконом"))
                return normalizedClass.Contains("эконом") || normalizedClass.Contains("economy");

            if (normalizedTariff.Contains("комфорт"))
                return normalizedClass.Contains("комфорт") || normalizedClass.Contains("comfort");

            if (normalizedTariff.Contains("бизнес"))
                return normalizedClass.Contains("бизнес") || normalizedClass.Contains("business");

            return normalizedClass.Contains(normalizedTariff);
        }

        private void LoadUsersAndCabin()
        {
            try
            {
                var users = _flightService.GetUsers();
                Users.Clear();
                foreach (var u in users)
                {
                    Users.Add(u);
                }
                SelectedUser = Users.FirstOrDefault();

                var freeSeatsFromDb = _flightService.GetSeatsForFlight(Flight.IdFlights) ?? new System.Collections.Generic.List<SeatDTO>();
                var matchingFreeSeats = freeSeatsFromDb
                    .Where(s => IsSeatAllowedForTariff(s.ClassType))
                    .ToList();

                CabinRows.Clear();

                // Простая вертикальная схема салона: 3 ряда по 4 места (2 слева у окна, 2 справа у окна)
                string[] leftCols = { "A", "B" };
                string[] rightCols = { "C", "D" };
                decimal[] rowExtraFees = { 800m, 400m, 0m };

                for (int rowIndex = 0; rowIndex < 3; rowIndex++)
                {
                    int rowNum = rowIndex + 1;
                    decimal feeForRow = rowExtraFees[rowIndex];

                    var rowModel = new SeatRowModel { RowNumber = rowNum };

                    foreach (var col in leftCols)
                    {
                        var dbSeat = matchingFreeSeats.FirstOrDefault();
                        if (dbSeat != null) matchingFreeSeats.Remove(dbSeat);

                        string label = $"{rowNum}{col}";
                        bool available = dbSeat != null;
                        decimal fee = dbSeat != null && dbSeat.ExtraFee > 0 ? dbSeat.ExtraFee : feeForRow;

                        rowModel.LeftSeats.Add(new SeatSlotModel
                        {
                            IdSeats = dbSeat?.IdSeats ?? 0,
                            RowNumber = rowNum,
                            ColumnLetter = col,
                            SeatLabel = label,
                            FullSeatText = dbSeat?.SeatNumber ?? $"{label} ({SelectedTariffName})",
                            ClassType = dbSeat?.ClassType ?? SelectedTariffName,
                            ExtraFee = available ? fee : 0m,
                            IsAvailable = available
                        });
                    }

                    foreach (var col in rightCols)
                    {
                        var dbSeat = matchingFreeSeats.FirstOrDefault();
                        if (dbSeat != null) matchingFreeSeats.Remove(dbSeat);

                        string label = $"{rowNum}{col}";
                        bool available = dbSeat != null;
                        decimal fee = dbSeat != null && dbSeat.ExtraFee > 0 ? dbSeat.ExtraFee : feeForRow;

                        rowModel.RightSeats.Add(new SeatSlotModel
                        {
                            IdSeats = dbSeat?.IdSeats ?? 0,
                            RowNumber = rowNum,
                            ColumnLetter = col,
                            SeatLabel = label,
                            FullSeatText = dbSeat?.SeatNumber ?? $"{label} ({SelectedTariffName})",
                            ClassType = dbSeat?.ClassType ?? SelectedTariffName,
                            ExtraFee = available ? fee : 0m,
                            IsAvailable = available
                        });
                    }

                    CabinRows.Add(rowModel);
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка загрузки схемы салона/пользователей: {ex.Message}";
            }
        }

        private void RecalculatePrice()
        {
            decimal baseFlightCost = Flight.BasePrice * TariffMultiplier * PassengersCount;

            decimal perSeatFee = (IsSelectSeatEnabled && SelectedSeat != null)
                ? SelectedSeat.ExtraFee
                : 0m;
            SeatExtraFeeTotal = perSeatFee * PassengersCount;

            decimal subtotal = baseFlightCost + SeatExtraFeeTotal;

            bool isTenthFlight = false;
            if (SelectedUser != null)
            {
                int ticketCount = _flightService.GetUserTicketsCount(SelectedUser.IdUsers);
                isTenthFlight = ((ticketCount + 1) % 10) == 0;
            }

            DiscountAmount = isTenthFlight ? Math.Round(subtotal * 0.15m, 2) : 0m;
            FinalPrice = Math.Max(0m, Math.Round(subtotal - DiscountAmount, 2));
            UpdateOrderSummary();
        }

        private void UpdateOrderSummary()
        {
            string seatInfo = (IsSelectSeatEnabled && SelectedSeat != null)
                ? $"{SelectedSeat.SeatLabel} ({SelectedTariffName}, доплата {SelectedSeat.ExtraFee:N0} ₽)"
                : "Без выбора места";

            string passengerText = string.IsNullOrWhiteSpace(PassengerFullName) ? "не указано" : PassengerFullName;

            string discountInfo = DiscountAmount > 0
                ? $"Скидка лояльности (10-й полёт): -{DiscountAmount:N0} ₽\n"
                : string.Empty;

            OrderSummaryText =
                $"Рейс: {Flight.DepartureCity} → {Flight.ArrivalCity} ({Flight.DepartureTime:dd.MM.yyyy HH:mm})\n" +
                $"Пассажир: {passengerText} • Тариф: {SelectedTariffName} • Пассажиров: {PassengersCount}\n" +
                $"Место: {seatInfo}\n" +
                discountInfo +
                $"Итого к оплате: {FinalPrice:N0} ₽";
        }

        private void ConfirmAndPay()
        {
            StatusMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(LastName) || string.IsNullOrWhiteSpace(FirstName))
            {
                StatusMessage = "Введите фамилию и имя пассажира.";
                return;
            }

            if (string.IsNullOrWhiteSpace(PassportData))
            {
                StatusMessage = "Введите паспортные данные пассажира.";
                return;
            }

            if (SelectedUser == null)
            {
                StatusMessage = "Не выбран пользователь системы.";
                return;
            }

            try
            {
                int? chosenSeatId = (IsSelectSeatEnabled && SelectedSeat != null && SelectedSeat.IdSeats > 0)
                    ? SelectedSeat.IdSeats
                    : (int?)null;

                bool paid = Payment.ProcessPayment(FinalPrice, out string paymentError);
                if (!paid)
                {
                    StatusMessage = paymentError;
                    MessageBox.Show(paymentError, "Ошибка оплаты", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int ticketId = _flightService.PurchaseTicket(
                    flightId: Flight.IdFlights,
                    userId: SelectedUser.IdUsers,
                    seatId: chosenSeatId,
                    fullName: PassengerFullName,
                    passport: PassportData,
                    finalPrice: FinalPrice);

                MessageBox.Show(
                    $"Билет №{ticketId} успешно оформлен!\n" +
                    $"Пассажир: {PassengerFullName}\n" +
                    $"Рейс: {Flight.DepartureCity} → {Flight.ArrivalCity}\n" +
                    $"Итого оплачено: {FinalPrice:N0} ₽",
                    "Покупка завершена",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                _closeAction?.Invoke();
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
                MessageBox.Show($"Не удалось оформить билет: {ex.Message}",
                    "Ошибка оформления", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}