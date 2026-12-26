using DomainModel.EF;
using Interfaces.Models;
using Interfaces.Repository;
using Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Services
{
    public class FlightService : IFlightService
    {
        private readonly IDbRepository_UnitOfWork_ _db;

        public FlightService(IDbRepository_UnitOfWork_ db)
        {
            _db = db;
        }

        public List<FlightDTO> GetAllFlights()
        {
            var list = _db.Flights.GetList();
            return list.Select(f => new FlightDTO
            {
                IdFlights = f.id_flights,
                IdAircrafts = f.id_aircrafts,
                DepartureAirportId = f.id_departure_airport,
                ArrivalAirportId = f.id_arrival_airport,
                DepartureAirpot = f.airports1 != null ? f.airports1.city : "",
                ArrivalAirport = f.airports != null ? f.airports.city : "",
                DepartureAirportCode = f.airports1 != null ? f.airports1.airport_code : "",
                ArrivalAirportCode = f.airports != null ? f.airports.airport_code : "",
                DepartureTime = f.departure_time,
                ArrivalTime = f.arrival_time,
                BasePrice = f.base_price,
                Status = f.status
            }).ToList();
        }

        public void CancelFlight(int id)
        {
            var fl = _db.Flights.GetItem(id);
            if (fl == null) return;
            fl.status = "Отменён";
            _db.Flights.Update(fl);
            _db.Save();
        }

        public List<SeatDTO> GetSeatsForFlight(int flightId)
        {
            var flight = _db.Flights.GetItem(flightId);
            if (flight == null || flight.aircrafts == null)
                return new List<SeatDTO>();

            int typeId = flight.aircrafts.id_aircraft_types;
            var taken = _db.Tickets.GetList()
                .Where(t => t.id_flights == flightId)
                .Select(t => t.id_seats)
                .ToList();

            return _db.Seats.GetList()
                .Where(s => s.id_aircraft_types == typeId)
                .Select(s => new SeatDTO
                {
                    IdSeats = s.id_seats,
                    SeatNumber = s.seat_number + " (" + s.class_type + ")",
                    ClassType = s.class_type,
                    ExtraFee = s.extra_fee ?? 0,
                    IsTaken = taken.Contains(s.id_seats)
                })
                .ToList();
        }

        public List<UserDTO> GetUsers()
        {
            return _db.Users.GetList()
                .Where(u => u.access_type == "User")
                .Select(u => new UserDTO
                {
                    IdUsers = u.id_users,
                    Login = u.login,
                    AccessType = u.access_type
                }).ToList();
        }

        public List<PassengerDTO> GetPassengers()
        {
            return _db.Passengers.GetList()
                .Select(p => new PassengerDTO
                {
                    IdPassangers = p.id_passengers,
                    FullName = p.full_name,
                    Passport = p.passport
                }).ToList();
        }

        public List<AirportDTO> GetAirports()
        {
            return _db.Airports.GetList()
                .Select(a => new AirportDTO
                {
                    IdAirports = a.id_airports,
                    AirportCode = a.airport_code,
                    City = a.city
                }).ToList();
        }

        public List<AircraftDTO> GetAircrafts()
        {
            return _db.Aircrafts.GetList()
                .Select(a => new AircraftDTO
                {
                    IdAircrafts = a.id_aircrafts,
                    DisplayName = (a.aircraft_types != null
                        ? a.aircraft_types.name_of_aircraft_types
                        : "") + " / " + a.board_number
                }).ToList();
        }

        public int GetUserTicketsCount(int userId)
        {
            return _db.Tickets.GetList().Count(t => t.id_users == userId);
        }

        public FlightCreateDTO GetFlightById(int id)
        {
            var f = _db.Flights.GetItem(id);
            if (f == null) return null;
            return new FlightCreateDTO
            {
                IdFlights = f.id_flights,
                IdDepartureAirport = f.id_departure_airport,
                IdArrivalAirport = f.id_arrival_airport,
                IdAircrafts = f.id_aircrafts,
                DepartureTime = f.departure_time,
                ArrivalTime = f.arrival_time,
                Status = f.status,
                BasePrice = f.base_price
            };
        }

        public void CreateFlight(FlightCreateDTO dto)
        {
            _db.Flights.Create(new flights
            {
                id_departure_airport = dto.IdDepartureAirport,
                id_arrival_airport = dto.IdArrivalAirport,
                id_aircrafts = dto.IdAircrafts,
                departure_time = dto.DepartureTime,
                arrival_time = dto.ArrivalTime,
                status = dto.Status,
                base_price = dto.BasePrice
            });
            _db.Save();
        }

        public void UpdateFlight(FlightCreateDTO dto)
        {
            var fl = _db.Flights.GetItem(dto.IdFlights);
            if (fl == null) return;
            fl.id_departure_airport = dto.IdDepartureAirport;
            fl.id_arrival_airport = dto.IdArrivalAirport;
            fl.id_aircrafts = dto.IdAircrafts;
            fl.departure_time = dto.DepartureTime;
            fl.arrival_time = dto.ArrivalTime;
            fl.status = dto.Status;
            fl.base_price = dto.BasePrice;
            _db.Flights.Update(fl);
            _db.Save();
        }

        public void DeleteFlight(int id)
        {
            _db.Flights.Delete(id);
            _db.Save();
        }

        public int PurchaseTicket(
            int flightId,
            int userId,
            int? seatId,
            string fullName,
            string passport,
            decimal finalPrice)
        {
            var flight = _db.Flights.GetItem(flightId);
            if (flight == null)
                throw new InvalidOperationException("Выбранный рейс не найден.");

            var takenSeatIds = _db.Tickets.GetList()
                .Where(t => t.id_flights == flightId && t.id_seats != null)
                .Select(t => t.id_seats)
                .ToList();

            int resolvedSeatId;

            if (seatId.HasValue)
            {
                if (IsSeatLockedByOther(flightId, seatId.Value, userId))
                    throw new InvalidOperationException("Место сейчас оформляет другой пользователь.");
                if (takenSeatIds.Contains(seatId.Value))
                    throw new InvalidOperationException("Выбранное место уже занято. Пожалуйста, выберите другое.");

                resolvedSeatId = seatId.Value;
            }
            else
            {
                var freeSeat = GetSeatsForFlight(flightId)
                    .FirstOrDefault(s => !s.IsTaken);

                if (freeSeat == null)
                    throw new InvalidOperationException("На этом рейсе не осталось свободных мест.");

                resolvedSeatId = freeSeat.IdSeats;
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

        public List<string> GetAvailableClassesForFlight(int flightId)
        {
            var flight = _db.Flights.GetItem(flightId);
            if (flight == null || flight.aircrafts == null)
                return new List<string>();

            int typeId = flight.aircrafts.id_aircraft_types;
            var taken = _db.Tickets.GetList()
                .Where(t => t.id_flights == flightId)
                .Select(t => t.id_seats)
                .ToList();

            return _db.Seats.GetList()
                .Where(s => s.id_aircraft_types == typeId && !taken.Contains(s.id_seats))
                .Select(s => s.class_type)
                .Distinct()
                .ToList();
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

        public bool TryLockSeat(int flightId, int seatId, int userId, out string error)
        {
            error = null;

            var oldLocks = _db.SeatLocks.GetList()
                .Where(l => (DateTime.Now - l.locked_at).TotalMinutes > 15)
                .ToList();
            foreach (var l in oldLocks)
            {
                _db.SeatLocks.Delete(l.id_seat_lock);
            }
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