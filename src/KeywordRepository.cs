using Microsoft.Data.Sqlite;

namespace Proiect1
{
    public sealed class KeywordRepository
    {
        private static readonly Lazy<KeywordRepository> instance = new Lazy<KeywordRepository>(() => new KeywordRepository());

        private KeywordRepository()
        {
            // blehhhh
        }

        public static KeywordRepository Instance = instance.Value;

        public async Task InitializeAsync()
        {
            using var conncetion = new SqliteConnection("Data Source=bazadedate.db");
            conncetion.Open();


            using var command = conncetion.CreateCommand();
            command.CommandText = Util.FetchFileContent("sql/Init.sql");
            // conncetion.CreateCommand(Util.FetchFileContent("sql/Init.sql"));
            conncetion.Close();
            
        }

        public async Task GetAllAsync()
        {
        }
        public async Task AddAsync()
        {
            
        }
        public async Task DeleteAsync()
        {
            
        }
    }
}