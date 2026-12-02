namespace Proiect1
{
    public class Util
    {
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
    }
}