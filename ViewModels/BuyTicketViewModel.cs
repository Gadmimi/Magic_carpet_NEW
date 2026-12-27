using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Interfaces.Models;
using Interfaces.Services;
using Magic_carpet.Models;
using Magic_carpet.Util;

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

        public string PriceBadgeText => ExtraFee > 0 ? $"+{ExtraFee:N0}" : "";

        public string ClassBadgeText
        {
            get
            {
                if (string.IsNullOrWhiteSpace(ClassType)) return "";
                var c = ClassType.Trim().ToLowerInvariant();
                if (c.Contains("бизнес")) return "Бизнес";
                if (c.Contains("комфорт")) return "Комфорт";
                if (c.Contains("эконом")) return "Эконом";
                return ClassType;
            }
        }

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

    public class PassengerInputModel : INotifyPropertyChanged
    {
        public int Index { get; set; }

        private string _lastName;
        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(); OnPropertyChanged(nameof(FullName)); }
        }

        private string _firstName;
        public string FirstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(); OnPropertyChanged(nameof(FullName)); }
        }

        private string _patronymic;
        public string Patronymic
        {
            get => _patronymic;
            set { _patronymic = value; OnPropertyChanged(); OnPropertyChanged(nameof(FullName)); }
        }

        private string _passportData;
        public string PassportData
        {
            get => _passportData;
            set { _passportData = value; OnPropertyChanged(); }
        }

        public string FullName => string.Join(" ",
            new[] { LastName?.Trim(), FirstName?.Trim(), Patronymic?.Trim() }
                .Where(s => !string.IsNullOrWhiteSpace(s)));

        private SeatSlotModel _selectedSeat;
        public SeatSlotModel SelectedSeat
        {
            get => _selectedSeat;
            set { _selectedSeat = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }

    public class BuyTicketViewModel : INotifyPropertyChanged
    {
        private readonly IFlightService _flightService;
        private readonly ITicketService _ticketService;
        private readonly IDialogService _dialogService;
        private readonly Action _closeAction;

        public FlightItemModel Flight { get; }
        public int PassengersCount { get; private set; }
        public string SelectedTariffName { get; private set; }
        public decimal TariffMultiplier { get; }

        public PaymentController Payment { get; } = new PaymentController();

        public ObservableCollection<SeatRowModel> CabinRows { get; } = new ObservableCollection<SeatRowModel>();
        public ObservableCollection<UserDTO> Users { get; } = new ObservableCollection<UserDTO>();
        public ObservableCollection<PassengerInputModel> Passengers { get; } = new ObservableCollection<PassengerInputModel>();

        private UserDTO _selectedUser;
        public UserDTO SelectedUser
        {
            get => _selectedUser;
            set { _selectedUser = value; OnPropertyChanged(); RecalculatePrice(); }
        }

        private int _activePassengerIndex;
        public int ActivePassengerIndex
        {
            get => _activePassengerIndex;
            set { _activePassengerIndex = value; OnPropertyChanged(); }
        }

        private bool _isSelectSeatEnabled;
        public bool IsSelectSeatEnabled
        {
            get => _isSelectSeatEnabled;
            set
            {
                _isSelectSeatEnabled = value;
                if (!_isSelectSeatEnabled) ClearSeatSelection();
                OnPropertyChanged();
                RecalculatePrice();
            }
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
            ITicketService ticketService,
            IDialogService dialogService,
            FlightItemModel flight,
            int passengersCount,
            string selectedTariffName,
            decimal tariffMultiplier,
            Action closeAction)
        {
            _flightService = flightService ?? throw new ArgumentNullException(nameof(flightService));
            _ticketService = ticketService ?? throw new ArgumentNullException(nameof(ticketService));
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            Flight = flight ?? throw new ArgumentNullException(nameof(flight));
            PassengersCount = Math.Max(1, passengersCount);
            SelectedTariffName = string.IsNullOrWhiteSpace(selectedTariffName) ? "Эконом" : selectedTariffName;
            TariffMultiplier = tariffMultiplier <= 0 ? 1m : tariffMultiplier;
            _closeAction = closeAction;

            SelectSeatCommand = new RelayCommand(obj =>
            {
                if (obj is SeatSlotModel slot && slot.IsAvailable)
                    ToggleSeatSelection(slot);
            });

            ConfirmAndPayCommand = new RelayCommand(obj => ConfirmAndPay());

            LoadUsersAndCabin();
            BuildPassengers();
            RecalculatePrice();
        }

        private void BuildPassengers()
        {
            Passengers.Clear();

            var presets = new[]
            {
                new { L = "Иванов", F = "Иван", P = "Иванович", Pass = "4501 123456" },
                new { L = "Петрова", F = "Анна", P = "Сергеевна", Pass = "4502 654321" },
                new { L = "Сидоров", F = "Пётр", P = "Алексеевич", Pass = "4503 789012" },
                new { L = "Кузнецова", F = "Мария", P = "Дмитриевна", Pass = "4504 345678" }
            };

            for (int i = 0; i < PassengersCount; i++)
            {
                var p = presets[i % presets.Length];
                Passengers.Add(new PassengerInputModel
                {
                    Index = i + 1,
                    LastName = p.L,
                    FirstName = p.F,
                    Patronymic = p.P,
                    PassportData = p.Pass
                });
            }

            ActivePassengerIndex = 0;
        }

        private void ToggleSeatSelection(SeatSlotModel slot)
        {
            var owner = Passengers.FirstOrDefault(p => p.SelectedSeat == slot);
            if (owner != null)
            {
                owner.SelectedSeat = null;
                slot.IsSelected = false;
                if (SelectedUser != null && slot.IdSeats > 0)
                    _ticketService.UnlockSeat(Flight.IdFlights, slot.IdSeats, SelectedUser.IdUsers);
                RecalculatePrice();
                return;
            }

            if (SelectedUser != null && slot.IdSeats > 0)
            {
                if (!_ticketService.TryLockSeat(Flight.IdFlights, slot.IdSeats, SelectedUser.IdUsers, out string err))
                {
                    _dialogService.ShowMessage(err);
                    return;
                }
            }

            var target = Passengers.FirstOrDefault(p => p.Index == ActivePassengerIndex + 1 && p.SelectedSeat == null)
                         ?? Passengers.FirstOrDefault(p => p.SelectedSeat == null);

            if (target == null)
            {
                target = Passengers.FirstOrDefault(p => p.Index == ActivePassengerIndex + 1) ?? Passengers.Last();
                if (target.SelectedSeat != null)
                {
                    target.SelectedSeat.IsSelected = false;
                    if (SelectedUser != null && target.SelectedSeat.IdSeats > 0)
                        _ticketService.UnlockSeat(Flight.IdFlights, target.SelectedSeat.IdSeats, SelectedUser.IdUsers);
                }
            }

            slot.IsSelected = true;
            target.SelectedSeat = slot;
            RecalculatePrice();
        }

        private void ClearSeatSelection()
        {
            foreach (var row in CabinRows)
            {
                foreach (var s in row.LeftSeats) s.IsSelected = false;
                foreach (var s in row.RightSeats) s.IsSelected = false;
            }
            if (SelectedUser != null)
            {
                foreach (var p in Passengers)
                {
                    if (p.SelectedSeat != null && p.SelectedSeat.IdSeats > 0)
                        _ticketService.UnlockSeat(Flight.IdFlights, p.SelectedSeat.IdSeats, SelectedUser.IdUsers);
                }
            }
            foreach (var p in Passengers) p.SelectedSeat = null;
            RecalculatePrice();
        }

        private bool IsSeatAllowedForTariff(string classType)
        {
            if (string.IsNullOrWhiteSpace(classType)) return true;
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
                foreach (var u in users) Users.Add(u);
                SelectedUser = Users.FirstOrDefault();

                var allSeatsFromDb = _flightService.GetSeatsForFlight(Flight.IdFlights)
                                     ?? new System.Collections.Generic.List<SeatDTO>();

                var matching = allSeatsFromDb
                    .Where(s => IsSeatAllowedForTariff(s.ClassType))
                    .ToList();

                var parsed = matching
                    .Select(s => new
                    {
                        Seat = s,
                        Row = ParseRowNumber(s.SeatNumber),
                        Col = ParseColumnLetter(s.SeatNumber)
                    })
                    .Where(x => x.Row > 0 && !string.IsNullOrEmpty(x.Col))
                    .OrderBy(x => x.Row)
                    .ThenBy(x => x.Col)
                    .ToList();

                CabinRows.Clear();

                if (parsed.Count == 0)
                {
                    CabinRows.Add(new SeatRowModel { RowNumber = 1 });
                    return;
                }

                foreach (var group in parsed.GroupBy(x => x.Row).OrderBy(g => g.Key))
                {
                    var rowModel = new SeatRowModel { RowNumber = group.Key };
                    var cols = group.OrderBy(x => x.Col).ToList();
                    int leftCount = cols.Count / 2;

                    for (int i = 0; i < cols.Count; i++)
                    {
                        var item = cols[i];
                        var slot = new SeatSlotModel
                        {
                            IdSeats = item.Seat.IdSeats,
                            RowNumber = group.Key,
                            ColumnLetter = item.Col,
                            SeatLabel = group.Key + item.Col,
                            FullSeatText = item.Seat.SeatNumber,
                            ClassType = item.Seat.ClassType,
                            ExtraFee = item.Seat.ExtraFee,
                            IsAvailable = !item.Seat.IsTaken
                            && !_ticketService.IsSeatLockedByOther(Flight.IdFlights, item.Seat.IdSeats, SelectedUser?.IdUsers ?? 0)
                        };

                        if (i < leftCount)
                            rowModel.LeftSeats.Add(slot);
                        else
                            rowModel.RightSeats.Add(slot);
                    }

                    CabinRows.Add(rowModel);
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка загрузки схемы салона: {ex.Message}";
            }
        }

        private int ParseRowNumber(string seatNumber)
        {
            if (string.IsNullOrWhiteSpace(seatNumber)) return 0;
            int i = 0;
            while (i < seatNumber.Length && char.IsDigit(seatNumber[i])) i++;
            if (i == 0) return 0;
            int.TryParse(seatNumber.Substring(0, i), out int row);
            return row;
        }

        private string ParseColumnLetter(string seatNumber)
        {
            if (string.IsNullOrWhiteSpace(seatNumber)) return "";
            int i = 0;
            while (i < seatNumber.Length && char.IsDigit(seatNumber[i])) i++;
            if (i >= seatNumber.Length) return "";
            return seatNumber.Substring(i, 1).ToUpperInvariant();
        }

        private void RecalculatePrice()
        {
            decimal seatFees = Passengers
                .Where(p => p.SelectedSeat != null)
                .Sum(p => p.SelectedSeat.ExtraFee);
            SeatExtraFeeTotal = seatFees;

            decimal subtotal = 0m;
            foreach (var p in Passengers)
            {
                int? seatId = p.SelectedSeat != null && p.SelectedSeat.IdSeats > 0
                    ? p.SelectedSeat.IdSeats
                    : (int?)null;

                subtotal += _ticketService.CalculateTicketPrice(
                    Flight.IdFlights,
                    SelectedUser?.IdUsers ?? 0,
                    seatId,
                    TariffMultiplier);
            }

            FinalPrice = Math.Max(0m, Math.Round(subtotal, 2));

            decimal withoutDiscount = Flight.BasePrice * TariffMultiplier * PassengersCount + SeatExtraFeeTotal;
            DiscountAmount = Math.Max(0m, Math.Round(withoutDiscount - FinalPrice, 2));

            UpdateOrderSummary();
        }

        private void UpdateOrderSummary()
        {
            var seatList = Passengers
                .Where(p => p.SelectedSeat != null)
                .Select(p => $"{p.Index}. {p.FullName}: {p.SelectedSeat.SeatLabel} ({p.SelectedSeat.ClassBadgeText}, +{p.SelectedSeat.ExtraFee:N0} ₽)")
                .ToList();

            string seatsText = seatList.Count > 0
                ? string.Join("\n", seatList)
                : "Без выбора места";

            string discountInfo = DiscountAmount > 0
                ? $"Скидка лояльности (10-й полёт): -{DiscountAmount:N0} ₽\n"
                : string.Empty;

            OrderSummaryText =
                $"Рейс: {Flight.DepartureCity} → {Flight.ArrivalCity} ({Flight.DepartureTime:dd.MM.yyyy HH:mm})\n" +
                $"Тариф: {SelectedTariffName} • Пассажиров: {PassengersCount}\n" +
                $"Места:\n{seatsText}\n" +
                discountInfo +
                $"Итого к оплате: {FinalPrice:N0} ₽";
        }

        private void ConfirmAndPay()
        {
            StatusMessage = string.Empty;

            foreach (var p in Passengers)
            {
                if (string.IsNullOrWhiteSpace(p.LastName) || string.IsNullOrWhiteSpace(p.FirstName))
                {
                    StatusMessage = $"Пассажир {p.Index}: введите фамилию и имя.";
                    return;
                }
                if (string.IsNullOrWhiteSpace(p.PassportData))
                {
                    StatusMessage = $"Пассажир {p.Index}: введите паспортные данные.";
                    return;
                }
            }

            if (SelectedUser == null)
            {
                StatusMessage = "Не выбран пользователь системы.";
                return;
            }

            try
            {
                bool paid = Payment.ProcessPayment(FinalPrice, out string paymentError);
                if (!paid)
                {
                    StatusMessage = paymentError;
                    _dialogService.ShowMessage(paymentError);
                    return;
                }

                var ticketIds = new System.Collections.Generic.List<int>();

                foreach (var p in Passengers)
                {
                    int? chosenSeatId = (IsSelectSeatEnabled && p.SelectedSeat != null && p.SelectedSeat.IdSeats > 0)
                        ? p.SelectedSeat.IdSeats
                        : (int?)null;

                    int ticketId = _ticketService.PurchaseTicket(
                        flightId: Flight.IdFlights,
                        userId: SelectedUser.IdUsers,
                        seatId: chosenSeatId,
                        fullName: p.FullName,
                        passport: p.PassportData,
                        tariffMultiplier: TariffMultiplier);

                    ticketIds.Add(ticketId);
                }

                _dialogService.ShowMessage(
                    $"Билеты успешно оформлены: {string.Join(", ", ticketIds)}\n" +
                    $"Рейс: {Flight.DepartureCity} → {Flight.ArrivalCity}\n" +
                    $"Пассажиров: {Passengers.Count}\n" +
                    $"Итого оплачено: {FinalPrice:N0} ₽");

                _closeAction?.Invoke();
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
                if (SelectedUser != null)
                {
                    foreach (var p in Passengers)
                    {
                        if (p.SelectedSeat != null && p.SelectedSeat.IdSeats > 0)
                            _ticketService.UnlockSeat(Flight.IdFlights, p.SelectedSeat.IdSeats, SelectedUser.IdUsers);
                    }
                }
                _dialogService.ShowMessage($"Не удалось оформить билет: {ex.Message}");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}