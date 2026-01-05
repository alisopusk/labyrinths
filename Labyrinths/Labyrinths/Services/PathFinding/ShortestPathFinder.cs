using Labyrinths.Interfaces;
using Labyrinths.Models;
using Path = Labyrinths.Models.Path;

namespace Labyrinths.Services.PathFinding;

public class ShortestPathFinder(IShortestPathStrategy strategy)
{
    public Path FindShortestPath(Maze maze, Cell start, Cell end)
    {
        return strategy.FindShortestPath(maze, start, end);
    }

    public static ShortestPathFinder CreateAstar()
    {
        return new ShortestPathFinder(new AstarStrategy());
    }

    public static ShortestPathFinder CreateDijkstra()
    {
        return new ShortestPathFinder(new DijkstraStrategy());
    }
}