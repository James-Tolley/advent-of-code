using AwesomeAssertions;
using NUnit.Framework;

namespace Day8.Tests
{
    [TestFixture]
    public class RopeTests
    {
        [Test]
        public void ConcatTest()
        {

            var rope = new Rope<char>("abcde".AsMemory())
                .Concat(new Rope<char>("fghij".AsMemory()));

            rope.Length.Should().Be(10);
            var s = new string(rope.ToArray());
            s.Should().Be("abcdefghij");
        }


        [Test]
        public void SliceTest()
        {
            var rope = new Rope<char>("abcde".AsMemory())
                           .Slice(1, 2);

            rope.Length.Should().Be(2);
            var s = new string(rope.ToArray());
            s.Should().Be("bc");
        }

        [Test]
        public void ReverseTest()
        {
            var rope = new Rope<char>("abcde".AsMemory())
                           .Reverse();

            rope.Length.Should().Be(5);
            var s = new string(rope.ToArray());
            s.Should().Be("edcba");
        }

        [Test]
        public void Day8ExampleTest()
        {
            Node<char> rope = new Rope<char>("abcde".AsMemory());

            var n = 0;
            while (rope.Length < 69)
            {
                rope = rope.Concat(rope.Slice(n, n+1).Reverse());
                n++;
            }

            Console.WriteLine(new string(rope.ToArray()));
            rope = rope.Slice(59, 8);

            var s = new string(rope.ToArray());
            s.Should().Be("dceacbed");
        }

        // Previous implementation Stack overflows when it gets too deep.
        [Test]
        public void StackOverflowTest()
        {
            Node<char> rope = new Rope<char>("xxxxx".AsMemory());

            for (var n = 0; n < 1_000_000; n++)
            {
                rope = rope.Concat(rope.Slice(n, n + 1).Reverse());
            }
            rope = rope.Slice(49000, 5);
            var s = new string(rope.ToArray());
            s.Should().Be("xxxxx");
        }
    }
}
