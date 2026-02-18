using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using AirportBoard.Library;

namespace WinFormsApp1
{
    /// <summary>
    /// Главная форма приложения. 
    /// Демонстрирует практическое использование библиотеки (п. 6).
    /// </summary>
    public partial class Form1 : Form
    {
        private FlightRepository _repository;
        private Airline _defaultAirline;

        public Form1()
        {
            InitializeComponent();
            // Инициализация репозитория (БД создастся в папке с программой)
            _repository = new FlightRepository("airport_board.db");
            _defaultAirline = new Airline("Aeroflot", "SU");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            try
            {
                var flights = _repository.LoadAllFlights();
                
                // Используем анонимные объекты для красивого вывода в таблицу
                dgvFlights.DataSource = flights.Select(f => new {
                    Номер = f.FlightNumber,
                    Тип = (f is ArrivalFlight) ? "Прибытие" : "Вылет",
                    Время = f.ScheduleTime.ToShortTimeString(),
                    Статус = f.Status,
                    Компания = f.Airline.Name,
                    Детали = f.GetDetails() // Полиморфный вызов (п. 3)
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}");
            }
        }

        private void btnAddArrival_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFlightNum.Text) || string.IsNullOrWhiteSpace(txtPlace.Text))
            {
                MessageBox.Show("Заполните номер рейса и город!");
                return;
            }

            // Создание объекта ArrivalFlight (п. 2, 9)
            var flight = new ArrivalFlight(txtFlightNum.Text, DateTime.Now, _defaultAirline, txtPlace.Text);
            
            // Подписка на событие (п. 8)
            flight.StatusChanged += (s, args) => MessageBox.Show($"Статус рейса {flight.FlightNumber} изменен на {args.NewStatus}");

            _repository.SaveFlight(flight);
            RefreshGrid();
            ClearInputs();
        }

        private void btnAddDeparture_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFlightNum.Text) || string.IsNullOrWhiteSpace(txtPlace.Text))
            {
                MessageBox.Show("Заполните номер рейса и город!");
                return;
            }

            // Создание объекта DepartureFlight (п. 2, 9)
            var flight = new DepartureFlight(txtFlightNum.Text, DateTime.Now.AddHours(1), _defaultAirline, txtPlace.Text, "Gate A1");
            
            _repository.SaveFlight(flight);
            RefreshGrid();
            ClearInputs();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFlights.CurrentRow != null)
            {
                string flightNum = dgvFlights.CurrentRow.Cells["Номер"].Value.ToString();
                _repository.DeleteFlight(flightNum);
                RefreshGrid();
            }
        }

        private void ClearInputs()
        {
            txtFlightNum.Clear();
            txtPlace.Clear();
        }
    }
}
