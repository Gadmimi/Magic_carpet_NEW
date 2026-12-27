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
                Status = ComputeStatus(f.status, f.departure_time)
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
            if (dto.ArrivalTime <= dto.DepartureTime)
                throw new InvalidOperationException("Время прилёта должно быть позже времени вылета.");

            if (dto.BasePrice <= 0)
                throw new InvalidOperationException("Цена должна быть положительной.");

            if (IsAircraftBusy(dto.IdAircrafts, dto.DepartureTime, dto.ArrivalTime))
                throw new InvalidOperationException("Выбранный борт уже занят другим рейсом в это время.");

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
            if (dto.ArrivalTime <= dto.DepartureTime)
                throw new InvalidOperationException("Время прилёта должно быть позже времени вылета.");

            if (dto.BasePrice <= 0)
                throw new InvalidOperationException("Цена должна быть положительной.");

            if (IsAircraftBusy(dto.IdAircrafts, dto.DepartureTime, dto.ArrivalTime, dto.IdFlights))
                throw new InvalidOperationException("Выбранный борт уже занят другим рейсом в это время.");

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

        private string ComputeStatus(string dbStatus, DateTime departureTime)
        {
            if (string.Equals(dbStatus, "Отменён", StringComparison.OrdinalIgnoreCase))
                return dbStatus;

            if (departureTime <= DateTime.Now.AddHours(1))
                return "Регистрация закрыта";

            return dbStatus;
        }
        private bool IsAircraftBusy(int aircraftId, DateTime departure, DateTime arrival, int? excludeFlightId = null)
        {
            return _db.Flights.GetList().Any(f =>
                f.id_aircrafts == aircraftId
                && (!excludeFlightId.HasValue || f.id_flights != excludeFlightId.Value)
                && f.status != "Отменён"
                && departure < f.arrival_time
                && arrival > f.departure_time);
        }
    }
}