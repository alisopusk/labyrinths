using Labyrinths.Models;

namespace Labyrinths.Interfaces;

public interface IMazeGenerationStrategy
{
    Maze Generate(int width, int height, int startX = 0, int startY = 0);
}