using SQLite;

namespace DailyReflect.Components.Models
{
    public class JournalTag
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public int JournalEntryId { get; set; }

        [Indexed]
        public int TagId { get; set; }
    }
}
