using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_part_A;
namespace TestProject
{
    [TestClass]
    public sealed class TestBand
    {       

        [TestMethod]
        public void PlayConcert_Test()
        {
            // Arrange
            Band band = new("The Testers", "Rock");
            // Act
            bool concertPlayed = band.PlayConcert();
            // Assert
            Assert.IsTrue(concertPlayed);
            Assert.IsTrue(band.IsChecked);
        }

        public void GetInfo_Band_Test()
        {
            // Arrange
            Band band = new("The Debuggers", "Jazz");
            string expectedInfo = "Band Name: The Debuggers, Genre: Jazz";
            // Act
            string info = band.GetInfo();
            // Assert
            Assert.AreEqual(expectedInfo, info);
        }
    }
}
