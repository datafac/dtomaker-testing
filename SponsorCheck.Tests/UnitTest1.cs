using DataFac.Template;
using Shouldly;
using Xunit;

namespace SponsorCheck.Tests
{
    public class SponsorCheckTests
    {
        [Fact]
        public void Test1()
        {
            var greeter = new MyClass1("Gandalf");
            string response = greeter.GetGreeting("Sauron");
            response.ShouldBe("Hello Sauron, my name is Gandalf.");
        }
    }
}
