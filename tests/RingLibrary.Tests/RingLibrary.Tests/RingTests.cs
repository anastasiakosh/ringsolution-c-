using Xunit;

namespace RingLibrary.Tests
{
    public class RingTests
    {
        [Fact]
        public void AddAndRead_Works()
        {
            var ring = new RingLibrary.Ring();
            ring.Add(10);
            Assert.Equal(10, ring.Read());
            Assert.Equal(1, ring.Count);
        }

        [Fact]
        public void OperatorAdd_Works()
        {
            var ring = new RingLibrary.Ring();
            ring = ring << "A";
            ring = ring << "B";
            Assert.Equal("A", ring.Read());
            Assert.Equal(2, ring.Count);
        }

        [Fact]
        public void Remove_Works()
        {
            var ring = new RingLibrary.Ring();
            ring = ring << "A";
            ring = ring << "B";
            ring = ring << "C";

            ring.Remove((object)"B");
            Assert.Equal(2, ring.Count);
            Assert.Equal("A", ring.Read());
        }

        [Fact]
        public void Clear_Works()
        {
            var ring = new RingLibrary.Ring();
            ring = ring << "X";
            ring = ring << "Y";

            ring.Clear();
            Assert.Equal(0, ring.Count);
            Assert.Null(ring.Read());
        }

        [Fact]
        public void OperatorShiftRight_Works()
        {
            var ring = new RingLibrary.Ring();
            ring = ring << "A";
            ring = ring << "B";
            ring = ring << "C";

            var item0 = ring >> 0;
            var item1 = ring >> 1;
            var item2 = ring >> 2;

            Assert.Equal("A", item0);
            Assert.Equal("B", item1);
            Assert.Equal("C", item2);
        }

        [Fact]
        public void IncrementDecrement_Works()
        {
            var ring = new RingLibrary.Ring();
            ring = ring << "A";
            ring = ring << "B";
            ring = ring << "C";

            Assert.Equal("A", ring.Read());
            ++ring;
            Assert.Equal("B", ring.Read());
            --ring;
            Assert.Equal("A", ring.Read());
        }

        [Fact]
        public void OperatorShiftRight_IndexOutOfRange_Throws()
        {
            var ring = new RingLibrary.Ring();
            ring = ring << "A";

            // 0 — корректно
            Assert.Equal("A", ring >> 0);

            // отрицательный индекс → IndexOutOfRangeException
            Assert.Throws<IndexOutOfRangeException>(() => { var x = ring >> -1; });

            // индекс больше Count → IndexOutOfRangeException
            Assert.Throws<IndexOutOfRangeException>(() => { var x = ring >> 1; });
        }

        [Fact]
        public void RemoveFromEmptyRing_DoesNotThrow()
        {
            var ring = new RingLibrary.Ring();
            var ex = Record.Exception(() => ring.Remove("X"));
            Assert.Null(ex);
        }

        [Fact]
        public void ReadFromEmptyRing_ReturnsNull()
        {
            var ring = new RingLibrary.Ring();
            Assert.Null(ring.Read());
        }

        [Fact]
        public void IncrementDecrementEmptyRing_DoesNotThrow()
        {
            var ring = new RingLibrary.Ring();

            var ex1 = Record.Exception(() => ++ring);
            var ex2 = Record.Exception(() => --ring);

            Assert.Null(ex1);
            Assert.Null(ex2);
        }

    }
}
