using DailyReflect.Components.Models;

namespace DailyReflect.Components.Services
{
    public class AnalyticsService
    {
        // Analytics results
        public int CurrentStreak { get; private set; }
        public int LongestStreak { get; private set; }
        public List<DateTime> MissedDays { get; private set; } = new();
        public Dictionary<string, int> MoodCounts { get; private set; } = new();
        public string MostFrequentMood { get; private set; } = "-";
        public Dictionary<string, int> TagCounts { get; private set; } = new();
        public List<int> WordCounts { get; private set; } = new();
        public List<string> EntryDates { get; private set; } = new();

        public void CalculateAnalytics(List<JournalEntry> journals, DateTime? startDate = null, DateTime? endDate = null)
        {
            var filtered = journals
                .Where(j => (!startDate.HasValue || j.Date >= startDate.Value) &&
                            (!endDate.HasValue || j.Date <= endDate.Value))
                .OrderBy(j => j.Date)
                .ToList();

            if (!filtered.Any())
            {
                // Reset all if no entries
                CurrentStreak = 0;
                LongestStreak = 0;
                MissedDays.Clear();
                MoodCounts.Clear();
                TagCounts.Clear();
                WordCounts.Clear();
                EntryDates.Clear();
                MostFrequentMood = "-";
                return;
            }

            CalculateStreaks(filtered);
            CalculateMoodAnalytics(filtered);
            CalculateTagAnalytics(filtered);
            CalculateWordCountTrends(filtered);
        }

        private void CalculateStreaks(List<JournalEntry> journals)
        {
            CurrentStreak = 0;
            LongestStreak = 0;
            MissedDays.Clear();

            int streak = 1;
            DateTime today = DateTime.Today;

            for (int i = 0; i < journals.Count; i++)
            {
                if (i > 0)
                {
                    int diff = (journals[i].Date - journals[i - 1].Date).Days;
                    if (diff == 1) streak++;
                    else if (diff > 1)
                    {
                        MissedDays.AddRange(Enumerable.Range(1, diff - 1)
                            .Select(d => journals[i - 1].Date.AddDays(d)));
                        streak = 1;
                    }
                }
                if (streak > LongestStreak) LongestStreak = streak;
            }

            var lastEntry = journals.Last().Date;
            CurrentStreak = (today - lastEntry).Days <= 1 ? streak : 0;
        }

        private void CalculateMoodAnalytics(List<JournalEntry> journals)
        {
            var moodCategories = new Dictionary<string, int>
            {
                { "Positive", 0 },
                { "Neutral", 0 },
                { "Negative", 0 }
            };

            var positiveMoods = new[] { "Happy", "Excited", "Relaxed", "Grateful", "Confident" };
            var neutralMoods = new[] { "Calm", "Thoughtful", "Curious", "Nostalgic", "Bored" };
            var negativeMoods = new[] { "Sad", "Angry", "Stressed", "Lonely", "Anxious" };

            foreach (var entry in journals)
            {
                var moods = new List<string> { entry.PrimaryMood };
                if (!string.IsNullOrWhiteSpace(entry.SecondaryMood))
                    moods.AddRange(entry.SecondaryMood.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

                foreach (var mood in moods)
                {
                    if (positiveMoods.Contains(mood)) moodCategories["Positive"]++;
                    else if (neutralMoods.Contains(mood)) moodCategories["Neutral"]++;
                    else if (negativeMoods.Contains(mood)) moodCategories["Negative"]++;
                }
            }

            MoodCounts = moodCategories;

            MostFrequentMood = journals
                .SelectMany(j => new List<string> { j.PrimaryMood }.Concat(
                    !string.IsNullOrEmpty(j.SecondaryMood)
                    ? j.SecondaryMood.Split(',', StringSplitOptions.TrimEntries)
                    : Array.Empty<string>()))
                .GroupBy(m => m)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault()?.Key ?? "-";
        }

        private void CalculateTagAnalytics(List<JournalEntry> journals)
        {
            TagCounts = journals
                .SelectMany(j => j.Tags ?? new List<string>())
                .GroupBy(t => t)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        private void CalculateWordCountTrends(List<JournalEntry> journals)
        {
            WordCounts = journals.Select(j => string.IsNullOrEmpty(j.Description) ? 0 : j.Description.Split(' ').Length).ToList();
            EntryDates = journals.Select(j => j.Date.ToString("dd MMM")).ToList();
        }
    }
}
