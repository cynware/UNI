using Spectre.Console;

namespace Proiect1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // SINGLETONS
            ModeratorStats moderatorStats = ModeratorStats.GetInstance();

            ////////////////////////////////////////////////////////
            bool exit = false;
            bool skipPause = false;
            while (!exit)
            {
                Console.Clear();

                // var panel = new Panel("haro everynyan :3");
                // AnsiConsole.Write(panel);

                var choice_main = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("Select an [green]option[/]:")
                .AddChoices("Moderate a message", "Key Words", "Moderate in Bulk", "Exit"));

                switch (choice_main)
                {
                    case "Moderate a message":
                        string mesaj = AnsiConsole.Ask<string>("[green]Enter a message[/]:");

                        // AnsiConsole.WriteLine(mesaj);
                        ModerationResult moderatedMessage = Moderator.Moderate(mesaj);

                        var verdict = "VERDICT: " + Enum.GetName(typeof(Verdict), moderatedMessage.Verdict) + "\n";
                        var bannedWordsTable = new Table();
                        bannedWordsTable.AddColumn("Banned Words");
                        foreach (var word in moderatedMessage.Found)
                        {
                            bannedWordsTable.AddRow(word);
                        }
                        AnsiConsole.Write(bannedWordsTable);
                        AnsiConsole.WriteLine("> " + moderatedMessage.Text);

                        Console.Clear();

                        var panel_results = new Panel(verdict + "> " + moderatedMessage.Text).Header("RESULTS").RoundedBorder();
                        AnsiConsole.Write(panel_results);
                        break;
                    case "Key Words":
                        var choice_keyWords = AnsiConsole.Prompt(new SelectionPrompt<string>()
                        .Title("(KEY WORDS) Select an [green]option[/]:")
                        .AddChoices("List", "Add", "Delete", "Back"));

                        switch(choice_keyWords)
                        {
                            case "Back":
                                skipPause = true;
                                break;
                            default:
                                break;
                        }
                        break;
                    case "Exit":
                        exit = true;
                        break;
                    default:
                        break;
                }

                if (!exit && !skipPause)
                {
                    skipPause = false;
                    AnsiConsole.Write("Press anything to continue...");
                    Console.ReadKey();
                }
            }
        }

    }
}