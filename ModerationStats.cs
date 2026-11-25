using Spectre.Console;

namespace Proiect1
{
    public sealed class ModeratorStats
    {
        public static ModeratorStats instance;

        private List<ModerationResult> resultHistory = new List<ModerationResult>();
        private ModeratorStats()
        {
            Moderator.MessageModerated += (ModerationResult result) =>
            {
                resultHistory.Add(result);
            };
        }
        /////////////////////////////////////////////////////////////////////////
        public static ModeratorStats GetInstance()
        {
            if (instance == null)
            {
                instance = new ModeratorStats();
            }
            return instance;
        }
        /////////////////////////////////////////////////////////////////////////
    }
}