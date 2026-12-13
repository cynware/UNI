using System.Diagnostics;
using Microsoft.Data.Sqlite;
using Spectre.Console;

namespace Proiect1
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            // SINGLETONS
            ModeratorStats moderatorStats = ModeratorStats.GetInstance();
            
            // INIT
            KeywordRepository keywordRepository = KeywordRepository.Instance.Value;
            try
            {
                await keywordRepository.InitializeAsync();
                var storedWords = await keywordRepository.GetAllAsync();
                Moderator.SetBannedWords(storedWords);
            }
            catch (SqliteException err)
            {
                AnsiConsole.MarkupLineInterpolated($"[red]Database error: {err.Message}[/]");
                return;
            }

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
                        ////////////////////////////////////////////////////////////////////////////
                        string mesaj = AnsiConsole.Ask<string>("[green]Enter a message[/]:");
                        if (string.IsNullOrEmpty(mesaj.Trim()))
                        {
                            AnsiConsole.WriteLine("Message cannot be empty.");
                            break;
                        }
                        else if(mesaj.Length > 500)
                        {
                            AnsiConsole.WriteLine("Message cannot exceed 500 characters.");
                            break;
                        }
                        ////////////////////////////////////////////////////////////////////////////
                        ModerationResult moderatedMessage = Moderator.Moderate(mesaj);
                        try
                        {
                            await ModerationLogRepository.Instance.LogAsync(moderatedMessage, mesaj);
                        }
                        catch (SqliteException err)
                        {
                            AnsiConsole.MarkupLineInterpolated($"[red]Could not save to the log: {err.Message}[/]");
                        }

                        var verdictTxt = Enum.GetName(typeof(Verdict), moderatedMessage.Verdict);
                        var verdict = $"VERDICT: [{Util.GetColorFromVerdict(moderatedMessage.Verdict)}]" + verdictTxt + "[/]\n";
                        var bannedWordsTable = new Table();
                        bannedWordsTable.AddColumn("Banned Words");
                        foreach (var word in moderatedMessage.Found)
                        {
                            bannedWordsTable.AddRow(word);
                        }
                        AnsiConsole.Write(bannedWordsTable);
                        AnsiConsole.WriteLine("> " + moderatedMessage.Text);

                        Console.Clear();

                        var panel_results = new Panel($"{verdict}>{moderatedMessage.Text}").Header("RESULTS").RoundedBorder();
                        AnsiConsole.Write(panel_results);
                        AnsiConsole.WriteLine(moderatedMessage.Found.Count);
                        break;
                    case "Key Words":
                        var choice_keyWords = AnsiConsole.Prompt(new SelectionPrompt<string>()
                        .Title("(KEY WORDS) Select an [green]option[/]:")
                        .AddChoices("List", "Add", "Delete", "<-- BACK"));

                        Console.Clear();
                        switch (choice_keyWords)
                        {
                            case "List":

                                var words = Moderator.GetBannedWords();
                                for (int i = 0; i < words.Count; i++)
                                {
                                    AnsiConsole.WriteLine(words[i]);
                                }
                                skipPause = false;
                                // AnsiConsole.Write(new Serp) -- intenet isnt workign and i forgot the thing
                                break;
                            case "Add":
                                var word = AnsiConsole.Ask<string>("Type in a key word: ");
                                if(string.IsNullOrEmpty(word.Trim()))
                                {
                                    AnsiConsole.WriteLine("Word cannot be null or empty.");
                                    break;
                                }
                                else if (word.Length > 64)
                                {
                                    AnsiConsole.WriteLine("Word cannot exceed 64 characters.");
                                    break;
                                }
                                else if(Moderator.GetBannedWords().Contains(word.ToLower())) // duplicate word
                                {
                                    AnsiConsole.WriteLine("Word already exists in the list.");
                                    break;
                                }

                                try
                                {
                                    if (await keywordRepository.AddAsync(word.Trim().ToLower()))
                                        Moderator.AddBannedWord(word.Trim().ToLower());
                                }
                                catch (SqliteException err)
                                {
                                    AnsiConsole.MarkupLineInterpolated($"[red]Database error: {err.Message}[/]");
                                }
                                break;
                            case "Delete":
                                var wordChoice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                                    .Title("Select a word to [green]delete[/] from the banned list:")
                                    .AddChoices(Moderator.GetBannedWords().ToArray().Append("<-- BACK")));

                                if (wordChoice != "<-- BACK")
                                {
                                    try
                                    {
                                        if (await keywordRepository.DeleteAsync(wordChoice))
                                            Moderator.RemoveBannedWord(wordChoice);
                                    }
                                    catch (SqliteException err)
                                    {
                                        AnsiConsole.MarkupLineInterpolated($"[red]Database error: {err.Message}[/]");
                                        skipPause = false;
                                        break;
                                    }
                                }
                                skipPause = true;
                                break;
                            case "<-- BACK":
                                skipPause = true;
                                break;
                            default:
                                break;
                        }
                        break;
                    case "Moderate in Bulk":
                        // cam lung dar ayaye
                        var files = Directory.Exists("content") ? Directory.GetFiles("content", "*.txt").Select(Path.GetFileName).OfType<string>().Order().ToList() : new List<string>();
                        
                        if (files.Count == 0)
                        {
                            AnsiConsole.WriteLine("No .txt files found in the content floder");
                            break;
                        }

                        var fileChoice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                            .Title("Select a [green]file[/] to moderate:")
                            .AddChoices(files.Append("<-- BACK")));
                        if (fileChoice == "<-- BACK") { skipPause = true; break; }

                        var path = Path.Combine("content", fileChoice);
                        if (!File.Exists(path))
                        {
                            AnsiConsole.WriteLine("File does not exist");
                            break;
                        }
                        ////////////////////////////////////////////////////////////////////////////////////////////
                        int total = 0, permis = 0, cenzurat = 0, blocat = 0;
                        var timp = Stopwatch.StartNew();
                        try
                        {
                            await foreach (string line in File.ReadLinesAsync(path))
                            {
                                if (string.IsNullOrWhiteSpace(line)) continue;
                                var result = Moderator.Moderate(line);

                                await ModerationLogRepository.Instance.LogAsync(result, line);
                                total++;

                                if (result.Verdict == Verdict.Permis) permis++;
                                else if (result.Verdict == Verdict.Cenzurat) cenzurat++;
                                else blocat++;
                            }
                        }
                        catch (IOException err)
                        {
                            AnsiConsole.MarkupLineInterpolated($"[red]Could not read the file: {err.Message}[/]");
                        }
                        catch (SqliteException err)
                        {
                            AnsiConsole.MarkupLineInterpolated($"[red]Database error: {err.Message}[/]");
                        }
                        timp.Stop();
                        ////////////////////////////////////////////////////////////////////////////////////////////
                        var report = new Table();
                        report.AddColumn("Report");
                        report.AddColumn("Value");
                        report.AddRow("Total messages", total.ToString());
                        report.AddRow("[green]Permis[/]", permis.ToString());
                        report.AddRow("[yellow]Cenzurat[/]", cenzurat.ToString());
                        report.AddRow("[red]Blocat[/]", blocat.ToString());
                        report.AddRow("Duration", $"{timp.ElapsedMilliseconds} ms");
                        AnsiConsole.Write(report);
                        ////////////////////////////////////////////////////////////////////////////////////////////
                        break;
                    case "Exit":
                        exit = true;
                        skipPause = true;
                        break;
                    default:
                        break;
                }

                if (!skipPause)
                {
                    skipPause = false;
                    AnsiConsole.Write("Press anything to continue...");
                    Console.ReadKey();
                }
            }
        }

    }
}