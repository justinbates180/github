using JB_Basic_App_GitHub;
using Xunit;
namespace JB_Basic_App_GitHub_Test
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
			Assert.Equal("[Justin Bates] - The Code Master", result);
		}
	}
}