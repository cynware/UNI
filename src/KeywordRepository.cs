using Microsoft.Data.Sqlite;
using Spectre.Console;

namespace Proiect1
{
    public sealed class KeywordRepository
    {
        public static readonly Lazy<KeywordRepository> Instance = new Lazy<KeywordRepository>(() => new KeywordRepository());

        private KeywordRepository()
        {
            // blehhhh
        }

        public async Task InitializeAsync()
        {
            using var connection = new SqliteConnection("Data Source=bazadedate.db");
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = Util.FetchFileContent("src/sql/Init.sql");
            await command.ExecuteNonQueryAsync();

        }

        public async Task<List<string>> GetAllAsync()
        {
            throw new NotImplementedException();
        }
        public async Task<bool> AddAsync(string keyword)
        {
            throw new NotImplementedException();
        }
        public async Task<bool> DeleteAsync(string keyword)
        {
            throw new NotImplementedException();
        }
    }
}