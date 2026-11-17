using DomainModel.EF;
using Interfaces.Repository;
using Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class TicketService : ITicketService
    {
        private readonly IDbRepository_UnitOfWork_ _db;

        public TicketService(IDbRepository_UnitOfWork_ db)
        {
            _db = db;
        }

        public bool BuyTicketWithDiscountAndFee(int flightId, int passengerId, int userId, int seatId, out string message)
        {
            var flight = _db.Flights.GetItem(flightId);
            var seat = _db.Seats.GetItem(seatId);
            var user = _db.Users.GetItem(userId);
            var passenger = _db.Passengers.GetItem(passengerId);

            if (flight == null || seat == null || user == null || passenger == null)
            {
                message = "Ошибка: не найдены связанные данные.";
                return false;
            }

            if (_db.Tickets.GetList().Any(t => t.id_flights == flightId && t.id_seats == seatId))
            {
                message = "Это место уже забронировано на данный рейс!";
                return false;
            }

            decimal baseAndFee = flight.base_price + (seat.extra_fee ?? 0);
            decimal finalPrice = baseAndFee;
            string discountText = "";

            if (user.access_type == "User")
            {
                int count = _db.Tickets.GetList().Count(t => t.id_users == userId);
                int next = count + 1;
                if (next % 10 == 0)
                {
                    finalPrice = baseAndFee * 0.8m;
                    discountText = $"\n\nВам предоставлена скидка 20%!\nЭто ваш {next}-й билет.";
                }
                else
                    discountText = $"\n\nДо скидки 20% осталось билетов: {10 - (next % 10)}";
            }

            _db.Tickets.Create(new tickets
            {
                id_flights = flightId,
                id_passengers = passengerId,
                id_users = userId,
                id_seats = seatId,
                final_price = finalPrice,
                purchase_date = DateTime.Now
            });
            _db.Save();

            message = $"Билет успешно зарегистрирован!\n\n" +
                      $"Пассажир: {passenger.full_name}\n" +
                      $"Пользователь: {user.login}\n" +
                      $"Место: {seat.seat_number} ({seat.class_type})\n" +
                      $"Базовая цена + доплата: {baseAndFee:N2} руб.\n" +
                      $"Итоговая цена: {finalPrice:N2} руб." + discountText;
            return true;
        }
    }
}
