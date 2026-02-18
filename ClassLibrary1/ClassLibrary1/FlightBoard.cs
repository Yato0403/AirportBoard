using System;
using System.Collections.Generic;
using System.Linq;

namespace AirportBoard.Library
{
    // Табло рейсов. 
    // Реализация отношения композиции (п. 9): табло управляет списком рейсов.
    public class FlightBoard
    {
        private List<Flight> _flights;

        public FlightBoard()
        {
            _flights = new List<Flight>();
        }

        public void AddFlight(Flight flight)
        {
            if (flight == null) throw new ArgumentNullException(nameof(flight));
            _flights.Add(flight);
        }

        public void RemoveFlight(string flightNumber)
        {
            var flight = _flights.FirstOrDefault(f => f.FlightNumber == flightNumber);
            if (flight != null)
            {
                _flights.Remove(flight);
            }
        }

        public IEnumerable<Flight> GetAllFlights() => _flights.AsReadOnly();

        public IEnumerable<Flight> GetArrivals() => _flights.OfType<ArrivalFlight>();

        public IEnumerable<Flight> GetDepartures() => _flights.OfType<DepartureFlight>();

        /// Демонстрация полиморфизма при выводе информации о всех рейсах.
        public List<string> GetBoardDisplay()
        {
            return _flights.Select(f => f.GetDetails()).ToList();
        }
    }
}
