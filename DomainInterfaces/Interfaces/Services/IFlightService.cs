using Interfaces.Models;
using System.Collections.Generic;

namespace Interfaces.Services
{
    public interface IFlightService
    {
        List<FlightDTO> GetAllFlights();
        List<SeatDTO> GetSeatsForFlight(int flightId);
        List<UserDTO> GetUsers();
        List<PassengerDTO> GetPassengers();
        List<AirportDTO> GetAirports();
        List<AircraftDTO> GetAircrafts();
        int GetUserTicketsCount(int userId);
        FlightCreateDTO GetFlightById(int id);
        void CreateFlight(FlightCreateDTO dto);
        void UpdateFlight(FlightCreateDTO dto);
        void DeleteFlight(int id);
        List<UserTicketDTO> GetUserTickets(int userId);

        List<string> GetAvailableClassesForFlight(int flightId);
        int PurchaseTicket(
            int flightId,
            int userId,
            int? seatId,
            string fullName,
            string passport,
            decimal finalPrice);
    }
}