using System.Globalization;
using Microsoft.Data.Sqlite;

namespace Proiect1
{
    public record ModerationLogEntry(DateTime CreatedAt, string Text, Verdict Verdict);

    public sealed class ModerationLogRepository
    {
        private static readonly Lazy<ModerationLogRepository> instance = new Lazy<ModerationLogRepository>(() => new ModerationLogRepository());

        private ModerationLogRepository() { }

        public static ModerationLogRepository Instance => instance.Value;

        public async Task LogAsync(ModerationResult result, string originalText)
        {
            using var connection = new SqliteConnection(Util.ConnectionString);
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO Moderations (CreatedAt, Text, Verdict) VALUES ($createdAt, $text, $verdict)";
            command.Parameters.AddWithValue("$createdAt", DateTime.UtcNow.ToString("o"));
            command.Parameters.AddWithValue("$text", originalText);
            command.Parameters.AddWithValue("$verdict", result.Verdict.ToString());
            await command.ExecuteNonQueryAsync();
        }

        public async Task<List<ModerationLogEntry>> GetRecentAsync(int count)
        {
            using var connection = new SqliteConnection(Util.ConnectionString);
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT CreatedAt, Text, Verdict FROM Moderations ORDER BY Id DESC LIMIT $count";
            command.Parameters.AddWithValue("$count", count);

            var result = new List<ModerationLogEntry>();
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                result.Add(new ModerationLogEntry(DateTime.Parse(reader.GetString(0), null, DateTimeStyles.RoundtripKind), reader.GetString(1), Enum.Parse<Verdict>(reader.GetString(2))));
            }
            return result;
        }
    }
}
