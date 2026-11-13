using MiniRadar;
using MiniRadar.Filtering;
using MiniRadar.Scoring;


var text = File.ReadAllText("jobs.json");
var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
var jobs = System.Text.Json.JsonSerializer.Deserialize<List<Job>>(text, options) ?? new List<Job>();

var filter = new JobFilter();
var scorer = new JobScorer();
var goodJobs = new List<Job>();

foreach (var job in jobs)
{
    if (filter.IsGood(job))
    {
        job.Score = scorer.Score(job);
        goodJobs.Add(job);
    }
}

var sorted = goodJobs.OrderByDescending(job => job.Score);

foreach (var job in sorted)
{
    Console.WriteLine($"{job.Score} Punkte - {job.Title} bei {job.Company} in {job.Location}");
}
Console.WriteLine($"Insgesamt: {goodJobs.Count} von {jobs.Count} Jobs passen");
