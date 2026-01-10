using SQLite;
using DailyReflect.Components.Models;

namespace DailyReflect.Components.Data
{
   public class JournalDatabase
    {
    private readonly SQLiteAsyncConnection _database;

    public JournalDatabase()
    {
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "journal.db");
        _database = new SQLiteAsyncConnection(dbPath);
        _database.CreateTableAsync<JournalEntry>().Wait();
    }

    public Task<List<JournalEntry>> GetAllEntries()
    {
        return _database.Table<JournalEntry>()
                        .OrderByDescending(e => e.Date)
                        .ToListAsync();
    }

    public Task<int> InsertEntry(JournalEntry entry)
    {
        return _database.InsertAsync(entry);
    }

    public Task<int> UpdateEntry(JournalEntry entry)
    {
        return _database.UpdateAsync(entry);
    }

    public Task<int> DeleteEntry(int id)
    {
        // Delete by primary key Id
        return _database.DeleteAsync<JournalEntry>(id);
    }

   public Task<JournalEntry> GetEntryByDate(DateTime date)
    {
        var start = date.Date;
        var end = date.Date.AddDays(1);

        return _database.Table<JournalEntry>()
                        .Where(e => e.Date >= start && e.Date < end)
                        .FirstOrDefaultAsync();
    }

}   
}