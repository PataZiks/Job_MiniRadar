using System;
using System.Collections.Generic;
using System.Text;

namespace MiniRadar.Filtering
{
    internal class JobFilter
    {
        private readonly List<string> _badWords = new List<string> { "senior", "praktikum", "lead" };

        public bool IsGood(Job job)
        {
            var title = job.Title.ToLower();
            var isBad = _badWords.Any(word => title.Contains(word));
            return !isBad;
        }
    }
}
