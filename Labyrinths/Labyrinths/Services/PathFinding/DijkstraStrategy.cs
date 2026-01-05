using System.Collections.Generic;
using System.Linq;
using Labyrinths.Interfaces;
using Labyrinths.Models;
using Path = Labyrinths.Models.Path;

namespace Labyrinths.Services.PathFinding;

public class DijkstraStrategy : IShortestPathStrategy
{
    public Path FindShortestPath(Maze maze, Cell start, Cell end)
    {
        if (!maze.IsWithin(start.X, start.Y) || !maze.IsWithin(end.X, end.Y))
        {
            return Path.Empty;
        }

        if (start.Type.IsWall || end.Type.IsWall)
        {
            return Path.Empty;
        }

        var distance = new Dictionary<Cell, int>();
        var previous = new Dictionary<Cell, Cell>();
        var unvisited = new HashSet<Cell>();

        for (var x = 0; x < maze.Width; ++x)
        {
            for (var y = 0; y < maze.Height; ++y)
            {
                var cell = maze.GetCell(x, y);
                distance[cell] = int.MaxValue;
                unvisited.Add(cell);
                previous[cell] = null!;
            }
        }

        distance[start] = 0;

        while (unvisited.Count > 0)
        {
            var current = unvisited.Where(cell => distance[cell] != int.MaxValue).OrderBy(cell => distance[cell]).FirstOrDefault();
            if (current == null)
            {
                break;
            }

            if (current == end)
            {
                return ReconstructPath(previous, start, end);
            }

            unvisited.Remove(current);
            var acceptableCells = maze.GetNeighbours(current).Where(cell => !cell.Type.IsWall).ToList();

            foreach (var neighbor in acceptableCells)
            {
                if (!unvisited.Contains(neighbor))
                {
                    continue;
                }

                var newDist = distance[current] + 1;
                if (newDist < distance[neighbor])
                {
                    distance[neighbor] = newDist;
                    previous[neighbor] = current;
                }
            }
        }

        return Path.Empty;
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