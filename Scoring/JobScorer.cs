using System;
using System.Collections.Generic;
using System.Text;

namespace MiniRadar.Scoring
{
    internal class JobScorer
    {
        public int Score(Job job)
        {
            var title = job.Title.ToLower();
            var score = 0;

            if (title.Contains("junior")) score += 3;
            if (title.Contains("trainee")) score += 3;
            if (title.Contains("c#")) score += 2;
            if (job.Location.Equals("Wien", StringComparison.OrdinalIgnoreCase)) score += 1;

            return score;
        }
    }
}
