using MiniRadar.Scoring;

namespace MiniRadar.Tests
{
    public class JobScorerTests
    {
        private static Job CreateJob(string title, string location) =>
            new Job { Title = title, Company = "Test", Location = location };

        [Theory]
        [InlineData("Junior C# Developer", "Wien", 6)]
        [InlineData("Junior Java Developer", "Wien", 4)]
        [InlineData("Trainee Software", "St. Pölten", 3)]
        [InlineData("Backend Developer", "Graz", 0)]
        [InlineData("Junior Developer", "wien", 4)]
        public void Score_ReturnsExpectedPoints(string title, string location, int expected)
        {
            var scorer = new JobScorer();

            var score = scorer.Score(CreateJob(title, location));

            Assert.Equal(expected, score);
        }
    }
}