using Interfaces.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
    }
}
