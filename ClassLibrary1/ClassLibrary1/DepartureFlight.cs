using System;

namespace AirportBoard.Library
{
    // Рейс на вылет. 
    // Реализация наследования (п. 2) и переопределения методов (п. 3).
    public class DepartureFlight : Flight
    {
        public string Destination { get; set; }
        public string Gate { get; set; }

        public DepartureFlight(string flightNumber, DateTime scheduleTime, Airline airline, string destination, string gate)
            : base(flightNumber, scheduleTime, airline)
        {
            Destination = destination;
            Gate = gate;
        }

        // Переопределенный метод (полиморфизм п. 3)
        public override string GetDetails()
        {
            return $"Вылет в {Destination}, Гейт: {Gate}, Рейс: {FlightNumber}, АК: {Airline.Name}, Время: {ScheduleTime:t}, Статус: {Status}";
        }

        public override string ToString()
        {
            return $"↑ {base.ToString()} (в {Destination})";
        }
    }
}
