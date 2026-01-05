using Labyrinths.Interfaces;
using Labyrinths.Models;

namespace Labyrinths.Services.Generation;

public class MazeGenerator(IMazeGenerationStrategy strategy)
{
    public Maze GenerateMaze(int width, int height, int startX = 0, int startY = 0)
    {
        return strategy.Generate(width, height, startX, startY);
    }

    public static MazeGenerator CreateDFS()
    {
        return new MazeGenerator(new DFSMazeGenerationStrategy());
    }

    public static MazeGenerator CreatePrim()
    {
        return new MazeGenerator(new PrimMazeGenerationStrategy());
    }
}