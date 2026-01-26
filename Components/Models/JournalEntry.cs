using SQLite;
using System.Text.Json;

namespace DailyReflect.Components.Models
{
    public class JournalEntry
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PrimaryMood { get; set; } = string.Empty;
        public string SecondaryMood { get; set; } = string.Empty;
        public DateTime Date { get; set; }

        public string TagsJson { get; set; } = "[]";

        [Ignore]
        public List<string> Tags
        {
            get => JsonSerializer.Deserialize<List<string>>(TagsJson) ?? new List<string>();
            set => TagsJson = JsonSerializer.Serialize(value);
        }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public bool IsLocked { get; set; } = false;
        public string? Pin { get; set; } = null;
    }
}
