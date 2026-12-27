using NUnit.Framework;
namespace AllInmates.Coop.Tests
{
    public class CellRoundTests
    {
        [Test]
        public void SoloOpensOnce()
        {
            var r = new CellRound(1, 1, 2, 3, 4);
            for (int i = 1; i < 4; i++) Assert.AreEqual(Step.Advanced, r.Press(0, i));
            Assert.AreEqual(Step.Opened, r.Press(0, 4));
            Assert.AreEqual(Step.AlreadyOpen, r.Press(0, 4));
            Assert.AreEqual(1, r.OpenCells);
            Assert.IsTrue(r.AllOpen);
        }

        [Test]
        public void MistakeOnlyResetsOnePlayer()
        {
            var r = new CellRound(4, 1, 2);
            for (int i = 0; i < 4; i++) r.Press(i, 1);
            Assert.AreEqual(Step.Reset, r.Press(2, 1));
            Assert.AreEqual(0, r.Progress(2));
            foreach (var i in new[] {0, 1, 3}) Assert.AreEqual(Step.Opened, r.Press(i, 2));
            Assert.IsFalse(r.AllOpen);
            r.Press(2, 1);
            r.Press(2, 2);
            Assert.IsTrue(r.AllOpen);
        }

        [Test]
        public void UnknownInputDoesNotChangeProgress()
        {
            var r = new CellRound(2, 1, 2);
            r.Press(0, 1);
            Assert.AreEqual(Step.Invalid, r.Press(0, 7));
            Assert.AreEqual(Step.Invalid, r.Press(2, 1));
            Assert.AreEqual(1, r.Progress(0));
        }

        [TestCase(0)]
        [TestCase(5)]
        public void RejectsBadSize(int n) =>
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new CellRound(n, 1));
    }
}
