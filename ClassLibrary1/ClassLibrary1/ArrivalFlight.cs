using System;

namespace AirportBoard.Library
{
    // Рейс на прибытие. 
    // Реализация наследования (п. 2) и переопределения методов (п. 3).
    public class ArrivalFlight : Flight
    {
        public string Origin { get; set; }

        public ArrivalFlight(string flightNumber, DateTime scheduleTime, Airline airline, string origin)
            : base(flightNumber, scheduleTime, airline)
        {
            Origin = origin;
        }

        // Переопределенный метод (полиморфизм п. 3)
        public override string GetDetails()
        {
            return $"Прибытие из {Origin}, Рейс: {FlightNumber}, АК: {Airline.Name}, Время: {ScheduleTime:t}, Статус: {Status}";
        }

        // Переопределенное свойство (полиморфизм п. 3 - имитация через переопределение поведения)
        public override string ToString()
        {
            return $"↓ {base.ToString()} (из {Origin})";
        }
    }
}
