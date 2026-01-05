using System;
using System.CommandLine;
using System.IO;
using Labyrinths.Services;
using Labyrinths.Services.PathFinding;
using Path = Labyrinths.Models.Path;

namespace Labyrinths.Commands;

public class SolveCommand
{
    public static Command Create()
    {
        var solveCommand = new Command("solve", "Solve a maze with specified algorithm and points.")
        {
            new Option<string>("--algorithm", getDefaultValue: () => "astar", description: "Algorithm to use (astar or dijkstra)"),
            new Option<string>("--file", description: "Input maze filePath"),
            new Option<string>("--start", description: "Start coordinates of the maze (x,y)"),
            new Option<string>("--end", description: "End coordinates of the maze (x,y)"),
            new Option<string?>("--output", description: "Output maze file (optional)")
        };

        solveCommand.SetHandler(HandlerSolveCommand,
            (Option<string>)solveCommand.Options[0],
            (Option<string>)solveCommand.Options[1],
            (Option<string>)solveCommand.Options[2],
            (Option<string>)solveCommand.Options[3],
            (Option<string?>)solveCommand.Options[4]);

        return solveCommand;
    }


    private static void HandlerSolveCommand(string algorithm, string file, string start, string end, string? output)
    {
        if (!File.Exists(file))
        {
            Console.WriteLine($"File {file} does not exist");
            return;
        }

        var startCoords = ParseCoordinates(start);
        var endCoords = ParseCoordinates(end);

        if (startCoords == null || endCoords == null)
        {
            return;
        }

        if (startCoords.Value.x < 0 || endCoords.Value.x < 0 || startCoords.Value.y < 0 || endCoords.Value.y < 0)
        {
            Console.WriteLine("Start and end coordinates must not be negative");
            return;
        }

        var serializer = new MazeFileSerializer();
        var maze = serializer.LoadFromFile(file);

        if (!maze.IsWithin(startCoords.Value.x, startCoords.Value.y))
        {
            Console.WriteLine("Start coordinates are outside maze");
            return;
        }

        if (!maze.IsWithin(endCoords.Value.x, endCoords.Value.y))
        {
            Console.WriteLine("End coordinates are outside maze");
            return;
        }

        if (startCoords.Value.x == endCoords.Value.x && startCoords.Value.y == endCoords.Value.y)
        {
            Console.WriteLine("Start and end coordinates must not be the same");
            return;
        }

        var startCell = maze.GetCell(startCoords.Value.x, startCoords.Value.y);
        var endCell = maze.GetCell(endCoords.Value.x, endCoords.Value.y);

        if (startCell.Type.IsWall || endCell.Type.IsWall)
        {
            Console.WriteLine("Start and end point must not be the walls");
            return;
        }

        startCell.MarkAsStart();
        endCell.MarkAsEnd();

        ShortestPathFinder finder;

        switch (algorithm.ToLower())
        {
            case "astar":
                finder = ShortestPathFinder.CreateAstar();
                break;
            case "dijkstra":
                finder = ShortestPathFinder.CreateDijkstra();
                break;
            default:
                Console.WriteLine("Unknown algorithm");
                return;
        }

        Path path = finder.FindShortestPath(maze, startCell, endCell);

        if (path.Exists)
        {
            foreach (var cell in path.Cells)
            {
                if (cell != startCell && cell != endCell)
                {
                    cell.MarkAsPath();
                }
            }
            if (string.IsNullOrEmpty(output))
            {
                Console.WriteLine("Shortest path:");
                MazeDisplay.DisplayWithPath(maze, path);
            }
            else
            {
                serializer.SaveToFile(maze, output);
                Console.WriteLine($"Maze saved to: {output}");
            }
        }

        else
        {
            Console.WriteLine("Solution not found");
        }
    }

    private static (int x, int y)? ParseCoordinates(string input)
    {
        var parts = input.Split(',');
        if (parts.Length != 2)
        {
            Console.WriteLine("Invalid coordinates, coordinates must be in the format 'x,y'");
            return null;
        }

        if (int.TryParse(parts[0], out var x) && int.TryParse(parts[1], out var y))
        {
            return (x, y);
        }
        else
        {
            Console.WriteLine("Invalid coordinates");
            return null;
        }
    }
}