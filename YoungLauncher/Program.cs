using System.Globalization;
using YoungGeneral.Anylizers;
using YoungGeneral.Anylizers.Alphabet;
using YoungGeneral.Expressions;
using YoungGeneral.Interpreter;
using YoungGeneral.Utility;

namespace YoungLauncher;

internal class Program
{
    private static string HelpInfo =
        "Help:\n" +
        "   h      Show the help: (young) or (young h)" +
        "\n\n" +
        "   ay     Analyses the project and saves the result for the subsequent launch of the project: (young ay)" +
        "\n" +
        "   ayr      Analyzes the project, then launches it: (young ayr [project-directory-path])" +
        "\n" +
        "   r      Launches the project: (young r [project-directory-path])" +
        "\n\n" +
        "   b     Build the project: (young b [output-directory-path]) UNAVAILABLE" +
        "\n" +
        "   br       Build and run the project: (young br [output-directory-path] [arguments-for-file]) UNAVAILABLE" +
        "\n\n" +
        "to get more information about any command, write: young h [command]";

    private static void Main(string[] args)
    {
#if DEBUG
        Test();
#else
        Console.Write('\n');

        if (2 < args.Length)
        {
            Operation(args[3]);
        }
        else
        {
            OutputHelpInfo();
        }

        Console.Write('\n');
        
#endif
    }

    private static void Test()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        Console.WriteLine("Testing.");
        Console.WriteLine();

        string source = "young = \"pisun\": number\n";
        Console.WriteLine("Source: \'" + source +"\'");
        Console.WriteLine();

        TimeTimer timer = TimeTimer.StartTimer();

        List<Lexeme> lexemes = YoungAlphabeticAnalyzer.AnalysisStepped(source);

        TimeSpan end = timer.GetTimeFromStart();

        foreach (var item in lexemes)
        {
            Console.WriteLine($"Type: {item.Type}, source: '{item.Source}', position: {item.DefPosition}");
        }
        Console.WriteLine("Time: " + end.TotalMilliseconds + " ms");
        Console.WriteLine();
        Console.WriteLine("Testing finished.");
    }

    private static void AnyInterTest()
    {
        string testCode = "young = 5: number\nyoung = young + 4\n";

        var lexemes = YoungAlphabeticAnalyzer.AnalysisStepped(testCode);

        var anylizer = new YoungSymbolicCodeAnalyzer();
        var info = anylizer.Analysis(lexemes.ToArray());

        var interpreter = new YoungInterpreter();
        interpreter.Interpret(info.CodeUnits.ToArray());
    }

    private static void OutputHelpInfo()
    {
        Console.Write(HelpInfo);
    }

    private static void Operation(string name)
    {
        switch (name)
        {
            case "help":
                OutputHelpInfo();
                break;

            case "analyse":
                Console.WriteLine("nothing");
                break;

            case "anylyserun":
                Console.WriteLine("nothing");
                break;

            case "run":
                Console.WriteLine("nothing");
                break;

            case "build":
                Console.WriteLine("This option disabled!");
                break;

            case "buildrun":
                Console.WriteLine("This option disabled!");
                break;

            default:
                Console.Write("The command: " + name + " is invalid.");
                break;
        }
    }
}