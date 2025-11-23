using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_part_A;
namespace TestProject
{
    [TestClass]
    public sealed class TestGoer
    {
        [TestMethod]
        public void BuyTicket_Test()
        {
            // Arrange
            Goer goer = new("Alice", 30);
            Band band = new("The Testers", "Rock");
            Concert concert = new(band, "15.08.2024", "20:00", 100);
            concert.GenerateTickets(3);
            Ticket expectedTicket = concert.Tickets[0];
            // Act
            Ticket purchasedTicket = goer.BuyTicket(concert);
            // Assert
            Assert.IsNotNull(purchasedTicket);
            Assert.AreEqual(expectedTicket, purchasedTicket);
            Assert.AreEqual(2, concert.Tickets.Count); 
        }

        [TestMethod]
        public void ReturnTicket_Test()
        {
            // Arrange
            Goer goer = new("Bob", 28);
            Band band = new("The Debuggers", "Jazz");
            Concert concert = new(band, "22.09.2024", "21:00", 150);
            concert.GenerateTickets(2);
            Ticket ticket = goer.BuyTicket(concert);
            // Act
            bool returnResult = goer.ReturnTicket(concert);
            // Assert
            Assert.IsTrue(returnResult);
            Assert.AreEqual(2, concert.Tickets.Count); 
            Assert.IsNull(goer.Ticket);
        }

        [TestMethod]   
        public void GetInfo_Goer_Test()
        {
            // Arrange
            Goer goer = new("Charlie", 35);
            string expectedInfo = "Goer Name: Charlie, Age: 35";
            // Act
            string info = goer.GetInfo();
            // Assert
            Assert.AreEqual(expectedInfo, info);
        }
    }
}
