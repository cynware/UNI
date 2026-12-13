using System.Text.RegularExpressions;
using Spectre.Console;

namespace Proiect1
{
    ////////////////////////////////////////
    public enum Verdict
    {
        Permis,
        Cenzurat,
        Blocat
    }
    ////////////////////////////////////////
    public record ModerationResult(string Text, Verdict Verdict, IReadOnlyList<string> Found);
    public class Moderator
    {
        public static event Action<ModerationResult>? MessageModerated;

        private static List<string> BANNED_WORDS_LIST = new List<string>();

        public static List<String> GetBannedWords()
        {
            return BANNED_WORDS_LIST;
        }

        public static void SetBannedWords(IEnumerable<string> words)
        {
            BANNED_WORDS_LIST = words.ToList();
        }

        public static List<string> AddBannedWord(string word)
        {
            if(BANNED_WORDS_LIST.Contains(word)) return BANNED_WORDS_LIST;
            
            BANNED_WORDS_LIST.Add(word);
            return BANNED_WORDS_LIST;
        }

           public static List<string> RemoveBannedWord(string word)
        {
            if(!BANNED_WORDS_LIST.Contains(word)) return BANNED_WORDS_LIST;
            
            BANNED_WORDS_LIST.Remove(word);
            return BANNED_WORDS_LIST;
        }

        //////////////////////////////////////////////////////////////////////////////////////
        public static ModerationResult Moderate(string msg)
        {
            List<string> foundCensoredWords = new List<string>();

            string modified = msg;
            for (int i = 0; i < BANNED_WORDS_LIST.Count; i++)
            {
                var pattern = @"\b" + BANNED_WORDS_LIST[i] + @"\b";
                Regex rgx = new Regex(pattern, RegexOptions.IgnoreCase);
                MatchCollection match = rgx.Matches(Markup.Escape(msg));

                foreach(Match item in match)
                {
                    foundCensoredWords.Add(item.Value);
                }

                // theres prolly a better way to do this but whateverd
                string censoredWord = "";
                foreach(char c in BANNED_WORDS_LIST[i])
                {
                    censoredWord += "*";
                }

                modified = Regex.Replace(modified, pattern, censoredWord, RegexOptions.IgnoreCase);
            }

            Verdict verdict = Verdict.Permis;
            if (foundCensoredWords.Count >= 3) verdict = Verdict.Blocat;
            else if (foundCensoredWords.Count >= 1) verdict = Verdict.Cenzurat;

            ModerationResult result = new ModerationResult(foundCensoredWords.Count >= 3 ? " REDACTED <" : modified, verdict, foundCensoredWords.AsReadOnly());
            MessageModerated?.Invoke(result);

            return result;
        }
    }
}