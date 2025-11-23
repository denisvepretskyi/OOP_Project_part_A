using Project_part_A;

namespace TestProject
{
    [TestClass]
    public sealed class TestConcert
    {
        [TestMethod]
        public void GenerateTickets_Test()
        {
            // Arrange 
            int kolvo = 10;
            Band band = new("BandName", "Genre");
            Concert concert = new(band, "20.10.2025", "19:00", 500);

            // Act
            concert.GenerateTickets(kolvo);

            // Assert
            Assert.AreEqual(kolvo, concert.Tickets.Count);
        }

        [TestMethod]
        public void SaleTicket_Test()
        {
            // Arrange 
            Band band = new("BandName", "Genre");
            Concert concert = new(band, "20.10.2025", "19:00", 500);
            concert.GenerateTickets(5);
            Ticket expected_res = concert.Tickets[0];
            // Act
            Ticket soldTicket = concert.SaleTicket();
            // Assert
            Assert.IsNotNull(soldTicket);
            Assert.AreEqual(soldTicket, expected_res);
            Assert.AreEqual(4, concert.Tickets.Count);
        }

        [TestMethod]
        public void AddGoerToList_Test()
        {
            // Arrange 
            Band band = new("BandName", "Genre");
            Concert concert = new(band, "20.10.2025", "19:00", 500);
            Goer goer = new("John Doe", 25);
            concert.GenerateTickets(5);
            Ticket ticket = concert.SaleTicket();
            goer.Ticket = ticket;
            // Act
            bool result = concert.AddGoerToList(goer);
            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(1, concert.Goers.Count);
            Assert.AreEqual(goer, concert.Goers[0]);
        }
    }
}
