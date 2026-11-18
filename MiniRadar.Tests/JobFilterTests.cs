using MiniRadar.Filtering;

namespace MiniRadar.Tests
{
    public class JobFilterTests
    {
        private static Job CreateJob(string title) =>
            new Job { Title = title, Company = "Test", Location = "Wien" };

        [Theory]
        [InlineData("Senior Java Architect")]
        [InlineData("Praktikum IT")]
        [InlineData("Team Lead Backend")]
        [InlineData("senior developer")]
        public void IsGood_ReturnsFalse_ForBadWords(string title)
        {
            var filter = new JobFilter();

            var result = filter.IsGood(CreateJob(title));

            Assert.False(result);
        }

        [Fact]
        public void IsGood_ReturnsTrue_ForJuniorJob()
        {
            var filter = new JobFilter();

            var result = filter.IsGood(CreateJob("Junior C# Developer"));

            Assert.True(result);
        }
    }
}