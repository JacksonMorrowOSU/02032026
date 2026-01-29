using JM_Basic_App_GitHub;

namespace JM_Basic_App_Core.Tests_
{
    public class UnitTest1
    {
        [Fact]
        public void TestNameProperty()
        {
            // Arrange
            Class1 tp = new Class1();
            // Act
            var result = tp.Name;
            // Assert
            Assert.Equal("[Jackson Morrow] - The Code Master", result);
        }
    }
}