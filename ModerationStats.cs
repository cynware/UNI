using Spectre.Console;

namespace Proiect1
{
    public sealed class ModeratorStats
    {
        public static ModeratorStats instance;

        private ModeratorStats()
        {
            Moderator.MessageModerated += (ModerationResult result) =>
            {
                AnsiConsole.WriteLine("Message moderated oop oop!");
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