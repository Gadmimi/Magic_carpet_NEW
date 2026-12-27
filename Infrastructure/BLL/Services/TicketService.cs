using DomainModel.EF;
using Interfaces.Models;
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
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        public int GetUserTicketsCount(int userId)
        {
            return _db.Tickets.GetList().Count(t => t.id_users == userId);
        }

        public List<UserTicketDTO> GetUserTickets(int userId)
        {
            var tickets = _db.Tickets.GetList()
                .Where(t => t.id_users == userId)
                .OrderByDescending(t => t.purchase_date)
                .ToList();

            var flights = _db.Flights.GetList();
            var airports = _db.Airports.GetList();
            var seats = _db.Seats.GetList();
            var passengers = _db.Passengers.GetList();

            return tickets.Select(t =>
            {
                var flight = flights.FirstOrDefault(f => f.id_flights == t.id_flights);
                var dep = flight != null ? airports.FirstOrDefault(a => a.id_airports == flight.id_departure_airport) : null;
                var arr = flight != null ? airports.FirstOrDefault(a => a.id_airports == flight.id_arrival_airport) : null;
                var seat = seats.FirstOrDefault(s => s.id_seats == t.id_seats);
                var passenger = passengers.FirstOrDefault(p => p.id_passengers == t.id_passengers);

                return new UserTicketDTO
                {
                    IdTickets = t.id_tickets,
                    RouteName = (dep != null ? dep.city : "") + " → " + (arr != null ? arr.city : ""),
                    DepartureAirportCode = dep != null ? dep.airport_code : "",
                    ArrivalAirportCode = arr != null ? arr.airport_code : "",
                    DepartureTime = flight != null ? flight.departure_time : DateTime.MinValue,
                    PurchaseDate = t.purchase_date,
                    SeatNumber = seat != null ? seat.seat_number : "",
                    ClassType = seat != null ? seat.class_type : "",
                    FinalPrice = t.final_price,
                    PassengerName = passenger != null ? passenger.full_name : "",
                    PassengerPassport = passenger != null ? passenger.passport : ""
                };
            }).ToList();
        }

        public decimal CalculateTicketPrice(int flightId, int userId, int? seatId, decimal tariffMultiplier)
        {
            var flight = _db.Flights.GetItem(flightId);
            if (flight == null) return 0m;

            decimal extraFee = 0m;
            if (seatId.HasValue)
            {
                var seat = _db.Seats.GetItem(seatId.Value);
                extraFee = seat?.extra_fee ?? 0m;
            }

            decimal baseAndFee = flight.base_price * tariffMultiplier + extraFee;
            int count = GetUserTicketsCount(userId);
            bool isTenth = ((count + 1) % 10) == 0;

            return Math.Round(isTenth ? baseAndFee * 0.90m : baseAndFee, 2);
        }

        public int PurchaseTicket(
            int flightId,
            int userId,
            int? seatId,
            string fullName,
            string passport,
            decimal tariffMultiplier)
        {
            var flight = _db.Flights.GetItem(flightId);
            if (flight == null)
                throw new InvalidOperationException("Выбранный рейс не найден.");

            if (flight.departure_time <= DateTime.Now.AddHours(1))
                throw new InvalidOperationException("Регистрация на рейс закрыта (менее часа до вылета).");

            var takenSeatIds = _db.Tickets.GetList()
                .Where(t => t.id_flights == flightId && t.id_seats != null)
                .Select(t => t.id_seats)
                .ToList();

            int resolvedSeatId;
            decimal seatFee = 0m;

            if (seatId.HasValue)
            {
                if (IsSeatLockedByOther(flightId, seatId.Value, userId))
                    throw new InvalidOperationException("Место сейчас оформляет другой пользователь.");
                if (takenSeatIds.Contains(seatId.Value))
                    throw new InvalidOperationException("Выбранное место уже занято. Пожалуйста, выберите другое.");

                resolvedSeatId = seatId.Value;
                var seat = _db.Seats.GetItem(resolvedSeatId);
                seatFee = seat?.extra_fee ?? 0m;
            }
            else
            {
                var freeSeat = GetFreeSeat(flightId);
                if (freeSeat == null)
                    throw new InvalidOperationException("На этом рейсе не осталось свободных мест.");

                resolvedSeatId = freeSeat.IdSeats;
                seatFee = freeSeat.ExtraFee;
            }

            var existingPassenger = _db.Passengers.GetList()
                .FirstOrDefault(p => string.Equals(p.passport, passport.Trim(), StringComparison.OrdinalIgnoreCase));

            int passengerId;
            if (existingPassenger != null)
            {
                passengerId = existingPassenger.id_passengers;
            }
            else
            {
                var newPassenger = new passengers
                {
                    full_name = fullName.Trim(),
                    passport = passport.Trim()
                };
                _db.Passengers.Create(newPassenger);
                _db.Save();
                passengerId = newPassenger.id_passengers;
            }

            decimal baseAndFee = flight.base_price * tariffMultiplier + seatFee;
            int count = GetUserTicketsCount(userId);
            bool isTenth = ((count + 1) % 10) == 0;
            decimal finalPrice = Math.Round(isTenth ? baseAndFee * 0.90m : baseAndFee, 2);

            var ticket = new tickets
            {
                id_flights = flightId,
                id_passengers = passengerId,
                id_users = userId,
                id_seats = resolvedSeatId,
                final_price = finalPrice,
                purchase_date = DateTime.Now
            };

            _db.Tickets.Create(ticket);
            _db.Save();

            UnlockSeat(flightId, resolvedSeatId, userId);

            return ticket.id_tickets;
        }

        private SeatDTO GetFreeSeat(int flightId)
        {
            var flight = _db.Flights.GetItem(flightId);
            if (flight == null || flight.aircrafts == null) return null;

            int typeId = flight.aircrafts.id_aircraft_types;
            var taken = _db.Tickets.GetList()
                .Where(t => t.id_flights == flightId)
                .Select(t => t.id_seats)
                .ToList();

            return _db.Seats.GetList()
                .Where(s => s.id_aircraft_types == typeId && !taken.Contains(s.id_seats))
                .Select(s => new SeatDTO
                {
                    IdSeats = s.id_seats,
                    SeatNumber = s.seat_number + " (" + s.class_type + ")",
                    ClassType = s.class_type,
                    ExtraFee = s.extra_fee ?? 0,
                    IsTaken = false
                })
                .FirstOrDefault();
        }
        public bool TryLockSeat(int flightId, int seatId, int userId, out string error)
        {
            error = null;

            var oldLocks = _db.SeatLocks.GetList()
                .Where(l => (DateTime.Now - l.locked_at).TotalMinutes > 15)
                .ToList();
            foreach (var l in oldLocks)
                _db.SeatLocks.Delete(l.id_seat_lock);
            if (oldLocks.Count > 0) _db.Save();

            var taken = _db.Tickets.GetList()
                .Any(t => t.id_flights == flightId && t.id_seats == seatId);
            if (taken)
            {
                error = "Место уже занято.";
                return false;
            }

            var existing = _db.SeatLocks.GetList()
                .FirstOrDefault(l => l.id_flights == flightId && l.id_seats == seatId);

            if (existing != null)
            {
                if (existing.id_users == userId)
                {
                    existing.locked_at = DateTime.Now;
                    _db.SeatLocks.Update(existing);
                    _db.Save();
                    return true;
                }
                error = "Место сейчас оформляет другой пользователь.";
                return false;
            }

            try
            {
                _db.SeatLocks.Create(new seat_locks
                {
                    id_flights = flightId,
                    id_seats = seatId,
                    id_users = userId,
                    locked_at = DateTime.Now
                });
                _db.Save();
                return true;
            }
            catch
            {
                error = "Место сейчас оформляет другой пользователь.";
                return false;
            }
        }

        public void UnlockSeat(int flightId, int seatId, int userId)
        {
            var existing = _db.SeatLocks.GetList()
                .FirstOrDefault(l => l.id_flights == flightId && l.id_seats == seatId && l.id_users == userId);
            if (existing != null)
            {
                _db.SeatLocks.Delete(existing.id_seat_lock);
                _db.Save();
            }
        }
        public bool IsSeatLockedByOther(int flightId, int seatId, int userId)
        {
            var existing = _db.SeatLocks.GetList()
                .FirstOrDefault(l => l.id_flights == flightId && l.id_seats == seatId);
            if (existing == null) return false;
            if (existing.id_users == userId) return false;
            return (DateTime.Now - existing.locked_at).TotalMinutes <= 15;
        }
    }
}
