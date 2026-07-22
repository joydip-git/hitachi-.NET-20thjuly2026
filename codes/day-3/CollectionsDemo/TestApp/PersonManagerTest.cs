using TestClient;
namespace TestApp
{
    [TestClass]
    public sealed class PersonManagerTest
    {
        [TestMethod]
        public void GetMethodTestPositive()
        {
            //arrange
            PersonManager manager = new();
            Person expected = new Person { Name = "anil", Id = 1 };

            //act

            Person ? actual = manager.Get(1);
            
            //assert
            if (actual != null)
            {
                Assert.AreEqual<Person>(expected, actual);                
                //expected.Equals(actual);
            }
        }
    }
}
