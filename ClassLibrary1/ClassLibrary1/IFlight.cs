using System;

namespace AirportBoard.Library
{
    /// Интерфейс для проектирования рейсов.
    /// Определяет основные свойства и методы для реализации конкретных пользовательских задач.
    public interface IFlight
    {
        string FlightNumber { get; set; }
        DateTime ScheduleTime { get; set; }
        string Status { get; set; }
        Airline Airline { get; set; }

        string GetDetails();
        void UpdateStatus(string newStatus);
    }
}
