using System.CommandLine;
using System.CommandLine.Builder;
using System.CommandLine.Parsing;
using Labyrinths.Commands;

namespace Labyrinths;

class Program
{
    private static int Main(string[] args)
    {
        var rootCommand = CreateCommand();

        var commandLineBuilder = new CommandLineBuilder(rootCommand)
            .UseVersionOption()
            .UseHelp()
            .Build();

        return commandLineBuilder.Invoke(args);
    }

    private static RootCommand CreateCommand()
    {
        var rootCommand = new RootCommand("Maze generator and solver CLI application.");

        rootCommand.AddCommand(GenerateCommand.Create());
        rootCommand.AddCommand(SolveCommand.Create());

        return rootCommand;
    }
}