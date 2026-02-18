using AirportBoard.Library;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace AirportBoard.Tests
{
    [TestClass]
    public class FlightTests
    {
        [TestMethod]
        public void TestInheritanceAndPolymorphism()
        {
            // Тестирование наследования и полиморфизма (п. 2, 3)
            Airline su = new Airline("Aeroflot", "SU");
            Flight arrival = new ArrivalFlight("SU123", DateTime.Now, su, "Moscow");
            Flight departure = new DepartureFlight("SU456", DateTime.Now.AddHours(2), su, "Berlin", "A1");

            Assert.IsInstanceOfType(arrival, typeof(Flight));
            Assert.IsInstanceOfType(departure, typeof(Flight));

            // Проверка полиморфного вызова GetDetails
            string arrivalDetails = arrival.GetDetails();
            string departureDetails = departure.GetDetails();

            Assert.IsTrue(arrivalDetails.Contains("Прибытие"));
            Assert.IsTrue(departureDetails.Contains("Вылет"));
        }

        [TestMethod]
        public void TestEvents()
        {
            // Тестирование событий (п. 8)
            Airline su = new Airline("Aeroflot", "SU");
            var flight = new ArrivalFlight("SU123", DateTime.Now, su, "Moscow");
            string receivedStatus = null;

            flight.StatusChanged += (sender, e) => {
                receivedStatus = e.NewStatus;
            };

            flight.UpdateStatus("Landed");

            Assert.AreEqual("Landed", receivedStatus);
            Assert.AreEqual("Landed", flight.Status);
        }

        [TestMethod]
        public void TestComposition()
        {
            // Тестирование композиции (п. 9)
            var board = new FlightBoard();
            Airline su = new Airline("Aeroflot", "SU");
            
            board.AddFlight(new ArrivalFlight("SU111", DateTime.Now, su, "London"));
            board.AddFlight(new DepartureFlight("SU222", DateTime.Now, su, "Paris", "B2"));

            Assert.AreEqual(2, board.GetAllFlights().Count());
            Assert.AreEqual(1, board.GetArrivals().Count());
            Assert.AreEqual(1, board.GetDepartures().Count());
        }
    }
}
