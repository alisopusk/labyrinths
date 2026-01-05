using Labyrinths.Models;
using Path = Labyrinths.Models.Path;

namespace Labyrinths.Interfaces;

public interface IShortestPathStrategy
{
    Path FindShortestPath(Maze maze, Cell start, Cell end);
}