using System.Windows;
using Interfaces.Models;
using Interfaces.Services;
using Magic_carpet.ViewModels;

namespace Magic_carpet.View
{
    public partial class UserTicketsWindow : Window
    {
        public UserTicketsWindow(ITicketService ticketService, UserDTO user)
        {
            InitializeComponent();
            DataContext = new UserTicketsViewModel(ticketService, user, () => Close());
        }
    }
}