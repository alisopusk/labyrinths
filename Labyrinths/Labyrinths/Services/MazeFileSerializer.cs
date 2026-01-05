using System.IO;
using Labyrinths.Models;

namespace Labyrinths.Services;

public class MazeFileSerializer
{
    public void SaveToFile(Maze maze, string filePath)
    {
        using var writer = new StreamWriter(filePath);

        for (var y = 0; y < maze.Height; ++y)
        {
            for (var x = 0; x < maze.Width; ++x)
            {
                writer.Write(maze.GetCell(x, y).GetTypeSymbol());
            }

            writer.WriteLine();
        }
    }

    public Maze LoadFromFile(string filePath)
    {
        var lines = File.ReadAllLines(filePath);
        var height = lines.Length;
        var width = lines[0].Length;

        var maze = new Maze(width, height);

        for (var y = 0; y < height; ++y)
        {
            for (var x = 0; x < width; ++x)
            {
                var cell = maze.GetCell(x, y);

                switch (lines[y][x])
                {
                    case '#':
                        cell.MarkAsWall();
                        break;
                    case ' ':
                        cell.MarkAsEmpty();
                        break;
                    case 'O':
                        cell.MarkAsStart();
                        break;
                    case 'X':
                        cell.MarkAsEnd();
                        break;
                    case '.':
                        cell.MarkAsPath();
                        break;

                }
            }
        }

        return maze;
    }
}