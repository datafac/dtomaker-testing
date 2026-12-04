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
            var obj = new MyClass1("Albert");

            obj.ToString().ShouldBe("Hello, Albert!");
        }
    }
}
