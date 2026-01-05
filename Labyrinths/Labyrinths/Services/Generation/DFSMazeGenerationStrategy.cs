using System;
using System.Collections.Generic;
using System.Linq;
using Labyrinths.Interfaces;
using Labyrinths.Models;

namespace Labyrinths.Services.Generation;

public class DFSMazeGenerationStrategy : IMazeGenerationStrategy
{
    private readonly Random _random = new Random();

    public Maze Generate(int width, int height, int startX = 0, int startY = 0)
    {
        var stack = new Stack<Cell>();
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
        start.MarkAsVisited();
        stack.Push(start);

        while (stack.Count > 0)
        {
            var current = stack.Pop();
            var neighbors = maze.GetNeighbours(current, 2).Where(c => !c.IsVisited && c.Type.IsWall && !IsOnBorder(c.X, c.Y, maze)).ToList();

            if (neighbors.Count > 0)
            {
                stack.Push(current);
                var next = neighbors[_random.Next(0, neighbors.Count)];
                RemoveWallBetween(current, next, maze);
                next.MarkAsEmpty();
                next.MarkAsVisited();
                stack.Push(next);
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

    public Maze Generate(int width, int height, int? startX = null, int? startY = null)
    {
        throw new NotImplementedException();
    }
}