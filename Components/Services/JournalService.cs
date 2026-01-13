using DailyReflect.Components.Models;
using DailyReflect.Components.Data;

namespace DailyReflect.Components.Services
{
    public class JournalService
    {
        private readonly JournalDatabase _db;

        public JournalService()
        {
            _db = new JournalDatabase();
        }

        public Task<List<JournalEntry>> GetAllEntries()
        {
            return _db.GetAllEntries();
        }

        public Task<JournalEntry> GetEntryByDate(DateTime date)
        {
            // Use the SQLite method that queries by Date
            return _db.GetEntryByDate(date);
        }

        public Task CreateEntry(JournalEntry entry)
        {
            entry.CreatedAt = DateTime.Now;
            entry.UpdatedAt = DateTime.Now;
            return _db.InsertEntry(entry);
        }

        public Task UpdateEntry(JournalEntry entry)
        {
            entry.UpdatedAt = DateTime.Now;
            return _db.UpdateEntry(entry);
        }

        public Task DeleteEntry(int id)
        {
            // Delete by Id (primary key)
            return _db.DeleteEntry(id);
        }

        
    }
}
