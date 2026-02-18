using System;

namespace AirportBoard.Library
{
    // Аргументы события изменения статуса рейса.
    // Реализация событий классов (п. 8).
    public class StatusChangedEventArgs : EventArgs
    {
        public string NewStatus { get; }
        public StatusChangedEventArgs(string newStatus) => NewStatus = newStatus;
    }
    // Абстрактный базовый класс для рейса. 
    // Реализация отношения наследования (п. 2) и полиморфизма (п. 3).
    // Данные описаны полями и свойствами (п. 4).
    public abstract class Flight : IFlight
    {
        // Поля (п. 4)
        private string _flightNumber;
        private DateTime _scheduleTime;
        private string _status;
        private Airline _airline;

        // Свойства (п. 4)
        public string FlightNumber
        {
            get => _flightNumber;
            set => _flightNumber = value;
        }

        public DateTime ScheduleTime
        {
            get => _scheduleTime;
            set => _scheduleTime = value;
        }

        public string Status
        {
            get => _status;
            set
            {
                if (_status != value)
                {
                    _status = value;
                    OnStatusChanged(new StatusChangedEventArgs(value));
                }
            }
        }

        public Airline Airline
        {
            get => _airline;
            set => _airline = value;
        }

        // Событие изменения статуса (п. 8)
        public event EventHandler<StatusChangedEventArgs> StatusChanged;

        protected virtual void OnStatusChanged(StatusChangedEventArgs e)
        {
            StatusChanged?.Invoke(this, e);
        }

        protected Flight(string flightNumber, DateTime scheduleTime, Airline airline)
        {
            FlightNumber = flightNumber;
            ScheduleTime = scheduleTime;
            Airline = airline;
            Status = "Scheduled";
        }

        // Абстрактный метод (полиморфизм п. 3)
        public abstract string GetDetails();

        // Перегруженный метод 1 (полиморфизм п. 3)
        public void UpdateStatus(string newStatus)
        {
            Status = newStatus;
        }

        // Перегруженный метод 2 (полиморфизм п. 3)
        public void UpdateStatus(string newStatus, DateTime newTime)
        {
            Status = newStatus;
            ScheduleTime = newTime;
        }

        public override string ToString()
        {
            return $"[{FlightNumber}] {ScheduleTime:HH:mm} - {Status}";
        }
    }
}
