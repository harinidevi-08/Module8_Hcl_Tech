using ShoppingApp;
using Xunit;

namespace DiscountCalculatorTests
{
    public class UnitTest1
    {
        private readonly DiscountCalculator calculator = new DiscountCalculator();

        [Fact]
        public void StandardDiscount_ReturnsCorrectPrice()
        {
            decimal result = calculator.CalculateFinalPrice(1000, 10);

            Assert.Equal(900, result);
        }

        [Fact]
        public void ZeroDiscount_ReturnsOriginalPrice()
        {
            decimal result = calculator.CalculateFinalPrice(1000, 0);

            Assert.Equal(1000, result);
        }

        [Fact]
        public void InvalidDiscount_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                calculator.CalculateFinalPrice(1000, 120));
        }
    }
}