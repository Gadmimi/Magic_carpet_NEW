using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Magic_carpet.ViewModels
{
    public class PaymentController : INotifyPropertyChanged
    {
        private string _cardNumber = "4276 5500 1928 8842";
        private string _cardHolder = "ALISA GALYAGINA";
        private string _expiryDate = "09/29";
        private string _cvc = "734";

        public string CardNumber
        {
            get => _cardNumber;
            set { _cardNumber = value; OnPropertyChanged(); }
        }

        public string CardHolder
        {
            get => _cardHolder;
            set { _cardHolder = value; OnPropertyChanged(); }
        }

        public string ExpiryDate
        {
            get => _expiryDate;
            set { _expiryDate = value; OnPropertyChanged(); }
        }

        public string Cvc
        {
            get => _cvc;
            set { _cvc = value; OnPropertyChanged(); }
        }

        public bool ProcessPayment(decimal amount, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (amount <= 0)
            {
                errorMessage = "Некорректная сумма к оплате.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(CardNumber) || string.IsNullOrWhiteSpace(ExpiryDate) || string.IsNullOrWhiteSpace(Cvc))
            {
                errorMessage = "Заполните реквизиты банковской карты.";
                return false;
            }

            return true;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}