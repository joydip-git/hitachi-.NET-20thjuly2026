using WordCountFinderApp.Logic;

namespace WordCountFinderTests
{
    public class WordCountFinderTest
    {
        [Fact]
        public void CountWordFrequencyTest()
        {
            //arrange
            WordCountFinder finder = new();
            SortedDictionary<string, int> expected = new()
            {
                ["dotnet"] = 1,
                ["i"] = 1,
                ["is"] = 1,
                ["joydip"] = 1,
                ["my"] = 1,
                ["name"] = 1,
                ["teach"] = 1
            };


            //act
            var actual = finder.CountWordFrequency("My Name is joydip. I teach dotnet");

            //assert
            Xunit.Assert.Equal<SortedDictionary<string, int>>(expected, actual);
        }

        [Fact]
        public void CountWordFrequencyExceptionTest()
        {
            //arrange
            WordCountFinder finder = new();

            Xunit.Assert.Throws<ArgumentException>(
                () =>
                {
                    finder.CountWordFrequency(string.Empty);
                });
        }
    }
}