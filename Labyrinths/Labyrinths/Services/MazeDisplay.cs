using System;
using Maze = Labyrinths.Models.Maze;
using Path = Labyrinths.Models.Path;

namespace Labyrinths.Services;

public class MazeDisplay
{
    public static void Display(Maze maze)
    {
        for (var y = 0; y < maze.Height; ++y)
        {
            for (var x = 0; x < maze.Width; ++x)
            {
                Console.Write(maze.GetCell(x, y).GetTypeSymbol());
            }
            Console.WriteLine();
        }
    }

    public static void DisplayWithPath(Maze maze, Path path)
    {
        foreach (var cell in path.Cells)
        {
            if (!cell.Type.IsStart && !cell.Type.IsEnd)
            {
                cell.MarkAsPath();
            }
        }
        Display(maze);
    }
}