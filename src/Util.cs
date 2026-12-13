namespace Proiect1
{
    public class Util
    {
        public const string ConnectionString = "Data Source=bazadedate.db";

        private static Dictionary<Verdict, string> verdictCol = new Dictionary<Verdict, string>
        {
          {Verdict.Permis, "green"},
          {Verdict.Cenzurat, "yellow"},
          {Verdict.Blocat, "red"}
        };

        public static string GetColorFromVerdict(Verdict verdict)
        {
            return verdictCol[verdict];
        }

        public static string? FetchFileContent(string path)
        {
            if (!File.Exists(path)) return null;
            return File.ReadAllText(path);
        }
    }
}