
using WarrantRiskMonitor.API.Models;
using WarrantRiskMonitor.API.Services;

namespace WarrantRiskMonitor.API.Tests
{
    public class WarrantCalculationServiceTests
    {
        [Theory]
        [InlineData("CALL", 120, 0.8)]
        [InlineData("CALL", 90, 0.5)]
        [InlineData("CALL", 80, 0.2)]
        [InlineData("PUT", 80, 0.8)]
        [InlineData("PUT", 90, 0.5)]
        [InlineData("PUT", 120, 0.2)]
        public void Calculate_ShouldReturnCorrectDelta(
            string warrantType,
            decimal marketPrice,
            decimal expectedDelta)
        {
            // Arrange：準備測試資料
            var warrant = new WarrantMaster
            {
                Warrant_ID = "W00002C",
                Warrant_Type = warrantType,
                Strike_Price = 90m,
                Conversion_Ratio = 0.3m,
                Position_Qty = 1500
            };

            var service = new WarrantCalculationService();

            // Act：執行計算
            var result = service.Calculate(warrant, marketPrice);

            // Assert：驗證 Delta
            Assert.Equal(expectedDelta, result.Delta);
        }


        [Theory]
        [InlineData("CALL", 120, 9)]
        [InlineData("CALL", 80, 0)]
        [InlineData("PUT", 80, 3)]
        [InlineData("PUT", 120, 0)]
        public void Calculate_ShouldReturnCorrectTheoryPrice(
            string warrantType,
            decimal marketPrice,
            decimal expectedTheoryPrice)
        {
            // Arrange
            var warrant = new WarrantMaster
            {
                Warrant_ID = "W00002C",
                Warrant_Type = warrantType,
                Strike_Price = 90m,
                Conversion_Ratio = 0.3m,
                Position_Qty = 1500
            };

            var service = new WarrantCalculationService();

            // Act
            var result = service.Calculate(warrant, marketPrice);

            // Assert
            Assert.Equal(expectedTheoryPrice, result.Theory_Price);
        }

        [Fact]
        public void Calculate_ShouldReturnCorrectHedgeQty()
        {
            // Arrange
            var warrant = new WarrantMaster
            {
                Warrant_ID = "W00002C",
                Warrant_Type = "CALL",
                Strike_Price = 90m,
                Conversion_Ratio = 0.3m,
                Position_Qty = 1500
            };

            var service = new WarrantCalculationService();

            // Act
            var result = service.Calculate(warrant, 120m);

            // Assert
            Assert.Equal(360m, result.Hedge_Qty);
        }


        [Fact]
        public void Calculate_InvalidWarrantType_ShouldThrowException()
        {
            // Arrange
            var warrant = new WarrantMaster
            {
                Warrant_ID = "W00003X",
                Warrant_Type = "INVALID",
                Strike_Price = 90m,
                Conversion_Ratio = 0.3m,
                Position_Qty = 1500
            };

            var service = new WarrantCalculationService();

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                service.Calculate(warrant, 120m));

            Assert.Equal("不支援的權證類型", exception.Message);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void Calculate_InvalidMarketPrice_ShouldThrowException(
    decimal marketPrice)
        {
            // Arrange
            var warrant = new WarrantMaster
            {
                Warrant_ID = "W00002C",
                Warrant_Type = "CALL",
                Strike_Price = 90m,
                Conversion_Ratio = 0.3m,
                Position_Qty = 1500
            };

            var service = new WarrantCalculationService();

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                service.Calculate(warrant, marketPrice));

            Assert.Equal("標的股價必須大於 0", exception.Message);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void Calculate_InvalidStrikePrice_ShouldThrowException(
    decimal strikePrice)
        {
            // Arrange
            var warrant = new WarrantMaster
            {
                Warrant_ID = "W00002C",
                Warrant_Type = "CALL",
                Strike_Price = strikePrice,
                Conversion_Ratio = 0.3m,
                Position_Qty = 1500
            };

            var service = new WarrantCalculationService();

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                service.Calculate(warrant, 120m));

            Assert.Equal("履約價格必須大於 0", exception.Message);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-0.3)]
        public void Calculate_InvalidConversionRatio_ShouldThrowException(
    decimal conversionRatio)
        {
            // Arrange
            var warrant = new WarrantMaster
            {
                Warrant_ID = "W00002C",
                Warrant_Type = "CALL",
                Strike_Price = 90m,
                Conversion_Ratio = conversionRatio,
                Position_Qty = 1500
            };

            var service = new WarrantCalculationService();

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                service.Calculate(warrant, 120m));

            Assert.Equal("行使比例必須大於 0", exception.Message);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(-100)]
        public void Calculate_InvalidPositionQty_ShouldThrowException(
    int positionQty)
        {
            // Arrange
            var warrant = new WarrantMaster
            {
                Warrant_ID = "W00002C",
                Warrant_Type = "CALL",
                Strike_Price = 90m,
                Conversion_Ratio = 0.3m,
                Position_Qty = positionQty
            };

            var service = new WarrantCalculationService();

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                service.Calculate(warrant, 120m));

            Assert.Equal("持有權證數量不可小於 0", exception.Message);
        }

        [Fact]
        public void Calculate_NullWarrant_ShouldThrowException()
        {
            // Arrange
            WarrantMaster? warrant = null;

            var service = new WarrantCalculationService();

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() =>
                service.Calculate(warrant!, 120m));
        }


    }
}
