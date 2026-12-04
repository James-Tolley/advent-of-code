using AwesomeAssertions;
using NUnit.Framework;

namespace Day4.Tests
{
    [TestFixture]
    public class SequenceSolverTests
    {
        [TestCase("rgbrgbrgbr", 3)]
        [TestCase("?rv", 2)]
        [TestCase("o??v???y", 5)]
        [TestCase("??bg?v??", 4)]
        [TestCase("??b?????", 1)]
        [TestCase("???", 1)]
        public void ExampleTests(string input, int expected)
        {
            var length = SequenceSolver.FindLength(input);
            length.Should().Be(expected);
        }
    }
}
