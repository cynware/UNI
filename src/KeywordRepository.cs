using Microsoft.Data.Sqlite;

namespace Proiect1
{
    public sealed class KeywordRepository
    {
        public static readonly Lazy<KeywordRepository> Instance = new Lazy<KeywordRepository>(() => new KeywordRepository());

        private KeywordRepository() { }

        public async Task InitializeAsync()
        {
            using var connection = new SqliteConnection(Util.ConnectionString);
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = Util.FetchFileContent("src/sql/Init.sql") ?? throw new FileNotFoundException("nu s a gasit fisieru init sql :(");
            await command.ExecuteNonQueryAsync();
        }

        public async Task<List<string>> GetAllAsync()
        {
            using var connection = new SqliteConnection(Util.ConnectionString);
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Keyword FROM Keywords ORDER BY Keyword";

            var result = new List<string>();
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                result.Add(reader.GetString(0));
            }
            return result;
        }

        public async Task<bool> AddAsync(string keyword)
        {
            using var connection = new SqliteConnection(Util.ConnectionString);
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "INSERT OR IGNORE INTO Keywords (Keyword) VALUES ($keyword)";
            command.Parameters.AddWithValue("$keyword", keyword);
            return await command.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> DeleteAsync(string keyword)
        {
            using var connection = new SqliteConnection(Util.ConnectionString);
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Keywords WHERE Keyword = $keyword";
            command.Parameters.AddWithValue("$keyword", keyword);
            return await command.ExecuteNonQueryAsync() > 0;
        }
    }
}
