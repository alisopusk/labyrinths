using System;
using System.Collections.Generic;
using System.Linq;
using Labyrinths.Interfaces;
using Labyrinths.Models;
using Path = Labyrinths.Models.Path;

namespace Labyrinths.Services.PathFinding;

public class AstarStrategy : IShortestPathStrategy
{
    public Path FindShortestPath(Maze maze, Cell start, Cell end)
    {
        if (!maze.IsWithin(start.X, start.Y) || !maze.IsWithin(end.X, end.Y) || start.Type.IsWall || end.Type.IsWall)
        {
            return Path.Empty;
        }

        var previous = new Dictionary<Cell, Cell>();
        var fScore = new Dictionary<Cell, int>();
        var gScore = new Dictionary<Cell, int>();
        var openSet = new HashSet<Cell>();

        for (var x = 0; x < maze.Width; ++x)
        {
            for (var y = 0; y < maze.Height; ++y)
            {
                var cell = maze.GetCell(x, y);
                gScore[cell] = int.MaxValue;
                fScore[cell] = int.MaxValue;
                previous[cell] = null!;
            }
        }

        gScore[start] = 0;
        fScore[start] = ManhattanDistanceHeuristic(start, end);
        openSet.Add(start);

        while (openSet.Count > 0)
        {
            var current = openSet.OrderBy(cell => fScore[cell]).First();

            if (current == end)
            {
                return ReconstructPath(previous, start, end);
            }

            openSet.Remove(current);

            foreach (var neighbor in maze.GetNeighbours(current).Where(cell => !cell.Type.IsWall))
            {
                var tentativeScore = gScore[current] + 1;

                if (tentativeScore < gScore[neighbor])
                {
                    previous[neighbor] = current;
                    gScore[neighbor] = tentativeScore;
                    fScore[neighbor] = gScore[neighbor] + ManhattanDistanceHeuristic(neighbor, end);

                    if (!openSet.Contains(neighbor))
                    {
                        openSet.Add(neighbor);
                    }
                }
            }
        }
        return Path.Empty;
    }

    private int ManhattanDistanceHeuristic(Cell a, Cell b)
    {
        return Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
    }

    private Path ReconstructPath(Dictionary<Cell, Cell> previous, Cell start, Cell end)
    {
        var path = new List<Cell>();
        var current = end;

        while (current != start)
        {
            path.Add(current);
            current = previous[current];
        }

        if (current == start)
        {
            path.Add(start);
            path.Reverse();
            return new Path(path);
        }

        return Path.Empty;
    }
}