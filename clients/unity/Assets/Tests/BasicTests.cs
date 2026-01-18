using NUnit.Framework;

namespace AaduPuliAttam.Tests
{
    [TestFixture]
    public class BasicTests
    {
        [Test]
        public void BasicTest_AlwaysPasses()
        {
            Assert.IsTrue(true);
        }

        [Test]
        public void BasicMath_Works()
        {
            Assert.AreEqual(4, 2 + 2);
        }
    }
}

