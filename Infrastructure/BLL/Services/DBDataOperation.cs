using DAL;
using DomainModel.EF;
using Interfaces.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class DBDataOperation
    {
        private readonly AirDB db = new AirDB();

        public List<FlightDTO> GetAllFlights()
        {
            var list = db.flights
                .Select(f => new
                {
                    f.id_flights,
                    DepartureCity = f.airports1.city,
                    ArrivalCity = f.airports.city,
                    f.departure_time,
                    f.arrival_time,
                    f.base_price,
                    f.status,
                    AircraftType = f.aircrafts.aircraft_types.name_of_aircraft_types,
                    BoardNumber = f.aircrafts.board_number
                })
                .ToList();

            return list.Select(f => new FlightDTO
            {
                IdFlights = f.id_flights,
                //RouteInfo = f.DepartureCity + " → " + f.ArrivalCity
                            //+ " (" + f.departure_time.ToString("dd.MM HH:mm") + ")",
                BasePrice = f.base_price,
                DepartureTime = f.departure_time,
                ArrivalTime = f.arrival_time,
                //Status = f.status,
                //AircraftName = f.AircraftType + " / " + f.BoardNumber
            }).ToList();
        }

        public List<SeatDTO> GetSeatsForFlight(int flightId)
        {
            var flight = db.flights
                .Include("aircrafts")
                .FirstOrDefault(f => f.id_flights == flightId);

            if (flight == null) return new List<SeatDTO>();

            int typeId = flight.aircrafts.id_aircraft_types;

            var takenSeats = db.tickets
                .Where(t => t.id_flights == flightId)
                .Select(t => t.id_seats)
                .ToList();

            return db.seats
                .Where(s => s.id_aircraft_types == typeId && !takenSeats.Contains(s.id_seats))
                .Select(s => new SeatDTO
                {
                    IdSeats = s.id_seats,
                    SeatNumber = s.seat_number + " (" + s.class_type + ")",
                    ClassType = s.class_type,
                    ExtraFee = s.extra_fee ?? 0
                }).ToList();
        }

        public List<UserDTO> GetUsers()
        {
            return db.users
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
            return db.passengers.Select(p => new PassengerDTO
            {
                IdPassangers = p.id_passengers,
                FullName = p.full_name,
                Passport = p.passport
            }).ToList();
        }

        public List<AirportDTO> GetAirports()
        {
            return db.airports.Select(a => new AirportDTO {
                IdAirports = a.id_airports,
                AirportCode = a.airport_code,
                City = a.city
            }).ToList();

            //return db.airports.Select(a => new AirportDTO
            //{
            //    IdAirports = a.id_airports,
            //    AirportCode = a.airport_code,
            //    AirportName = a.airport_name,
            //    City = a.city
            //}).ToList();
        }

        public int GetUserTicketsCount(int userId)
        {
            return db.tickets.Count(t => t.id_users == userId);
        }

        public List<AircraftDTO> GetAircrafts()
        {
            return db.aircrafts.Select(a => new AircraftDTO
            {
                IdAircrafts = a.id_aircrafts,
                DisplayName = a.aircraft_types.name_of_aircraft_types + " / " + a.board_number
            }).ToList();
        }

        public void CreateFlight(FlightCreateDTO dto)
        {
            var flight = new flights
            {
                id_departure_airport = dto.IdDepartureAirport,
                id_arrival_airport = dto.IdArrivalAirport,
                id_aircrafts = dto.IdAircrafts,
                departure_time = dto.DepartureTime,
                arrival_time = dto.ArrivalTime,
                status = dto.Status,
                base_price = dto.BasePrice
            };
            db.flights.Add(flight);
            db.SaveChanges();
        }

        public void UpdateFlight(FlightCreateDTO dto)
        {
            var fl = db.flights.FirstOrDefault(f => f.id_flights == dto.IdFlights);
            if (fl == null) return;

            fl.id_departure_airport = dto.IdDepartureAirport;
            fl.id_arrival_airport = dto.IdArrivalAirport;
            fl.id_aircrafts = dto.IdAircrafts;
            fl.departure_time = dto.DepartureTime;
            fl.arrival_time = dto.ArrivalTime;
            fl.status = dto.Status;
            fl.base_price = dto.BasePrice;
            db.SaveChanges();
        }

        public void DeleteFlight(int id)
        {
            var fl = db.flights.FirstOrDefault(f => f.id_flights == id);
            if (fl == null) return;
            db.flights.Remove(fl);
            db.SaveChanges();
        }

        public FlightCreateDTO GetFlightById(int id)
        {
            var f = db.flights.FirstOrDefault(x => x.id_flights == id);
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
        public List<string> GetAvailableClassesForFlight(int flightId)
        {
            var flight = db.flights
                .Include("aircrafts")
                .FirstOrDefault(f => f.id_flights == flightId);

            if (flight == null) return new List<string>();

            int typeId = flight.aircrafts.id_aircraft_types;

            var takenSeats = db.tickets
                .Where(t => t.id_flights == flightId)
                .Select(t => t.id_seats)
                .ToList();

            return db.seats
                .Where(s => s.id_aircraft_types == typeId && !takenSeats.Contains(s.id_seats))
                .Select(s => s.class_type)
                .Distinct()
                .ToList();
        }
    }
}
