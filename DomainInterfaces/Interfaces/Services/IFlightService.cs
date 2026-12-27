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
        FlightCreateDTO GetFlightById(int id);
        void CreateFlight(FlightCreateDTO dto);
        void UpdateFlight(FlightCreateDTO dto);
        void DeleteFlight(int id);
        void CancelFlight(int id);
        List<string> GetAvailableClassesForFlight(int flightId);
    }
}