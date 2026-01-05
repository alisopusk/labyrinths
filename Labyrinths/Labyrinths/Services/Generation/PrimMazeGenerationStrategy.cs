using System;
using System.Collections.Generic;
using System.Linq;
using Labyrinths.Interfaces;
using Labyrinths.Models;

namespace Labyrinths.Services.Generation;

public class PrimMazeGenerationStrategy : IMazeGenerationStrategy
{
    private readonly Random _random = new Random();

    public Maze Generate(int width, int height, int startX = 0, int startY = 0)
    {
        var frontiers = new List<Cell>();
        var mazeWidth = width + 2;
        var mazeHeight = height + 2;
        var maze = new Maze(mazeWidth, mazeHeight);

        var actualStartX = startX + 1;
        var actualStartY = startY + 1;

        if (!IsValidStartPosition(actualStartX, actualStartY, maze))
        {
            throw new ArgumentException("Start position must be inside the maze and not on the border.");
        }

        var start = maze.GetCell(actualStartX, actualStartY);
        start.MarkAsEmpty();

        var initialFrontiers = maze.GetNeighbours(start, 2).Where(c => c.Type.IsWall && !IsOnBorder(c.X, c.Y, maze) && !frontiers.Contains(c)).ToList();
        frontiers.AddRange(initialFrontiers);

        while (frontiers.Count > 0)
        {
            var frontier = frontiers[_random.Next(0, frontiers.Count)];
            frontiers.Remove(frontier);

            var inMazeNeighbors = maze.GetNeighbours(frontier, 2).Where(c => !c.Type.IsWall && !IsOnBorder(c.X, c.Y, maze)).ToList();

            if (inMazeNeighbors.Count > 0)
            {
                var neighbour = inMazeNeighbors[_random.Next(0, inMazeNeighbors.Count)];
                RemoveWallBetween(frontier, neighbour, maze);
                frontier.MarkAsEmpty();

                var newFrontiers = maze.GetNeighbours(frontier, 2).Where(c => c.Type.IsWall && !IsOnBorder(c.X, c.Y, maze) && !frontiers.Contains(c)).ToList();
                frontiers.AddRange(newFrontiers);
            }
        }

        return maze;
    }

    private static void RemoveWallBetween(Cell current, Cell next, Maze maze)
    {
        var wallX = (current.X + next.X) / 2;
        var wallY = (current.Y + next.Y) / 2;
        if (maze.IsWithin(wallX, wallY))
        {
            maze.GetCell(wallX, wallY).MarkAsEmpty();
        }
    }

    private static bool IsValidStartPosition(int x, int y, Maze maze)
    {
        return !IsOnBorder(x, y, maze) || maze.IsWithin(x, y);
    }

    private static bool IsOnBorder(int x, int y, Maze maze)
    {
        return x == 0 || x == maze.Width - 1 || y == 0 || y == maze.Height - 1;
    }
}