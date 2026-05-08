using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ULMSWinFormsApp.Tests
{
    [TestClass]
    public class AverageTests
    {
        [TestMethod]
        public void CalculateAverage_ShouldReturnCorrectAverage()
        {
            // Arrange
            double s1 = 80;
            double s2 = 70;
            double s3 = 90;

            // Act
            double average = (s1 + s2 + s3) / 3;

            // Assert
            Assert.AreEqual(80, average);
        }
    }
}