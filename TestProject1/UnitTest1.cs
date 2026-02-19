using Moq;

namespace TestProject1
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Test1()
        {
            var mockCOntactRepository = new Mock<Test>();
            mockCOntactRepository.Setup(x => x.ToString()).Returns("test");
                //mockCOntactRepository.
            Assert.Pass();
        }
    }
}