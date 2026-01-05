using System;
using System.CommandLine;
using Labyrinths.Services;
using Labyrinths.Services.Generation;

namespace Labyrinths.Commands;

public class GenerateCommand
{
    public static Command Create()
    {
        var generateCommand = new Command("generate", "Generate a maze with specified algorithm and dimensions.")
        {
            new Option<string>("--algorithm", getDefaultValue: () => "dfs", description: "Algorithm to generate the maze (dfs or prim)"),
            new Option<int>("--width", getDefaultValue: () => 10, description: "Width of the maze"),
            new Option<int>("--height", getDefaultValue: () => 10, description: "Height of the maze"),
            new Option<string?>("--output", description: "Output maze file (optional)")
        };

        generateCommand.SetHandler(HandleGenerateCommand,
            (Option<string>)generateCommand.Options[0],
            (Option<int>)generateCommand.Options[1],
            (Option<int>)generateCommand.Options[2],
            (Option<string?>)generateCommand.Options[3]);
        return generateCommand;
    }

    private static void HandleGenerateCommand(string algorithm, int width, int height, string? output)
    {
        if (width <= 0 || height <= 0)
        {
            Console.WriteLine("Sizes must be greater than 0");
            return;
        }

        MazeGenerator generator;

        switch (algorithm.ToLower())
        {
            case "dfs":
                generator = MazeGenerator.CreateDFS();
                break;
            case "prim":
                generator = MazeGenerator.CreatePrim();
                break;
            default:
                Console.WriteLine("Unknown algorithm");
                return;
        }

        var maze = generator.GenerateMaze(width, height);

        if (string.IsNullOrEmpty(output))
        {
            Console.WriteLine("Generated maze:");
            MazeDisplay.Display(maze);
        }
        else
        {
            new MazeFileSerializer().SaveToFile(maze, output);
            Console.WriteLine($"Maze generated and saved to: {output}");
        }
    }
}