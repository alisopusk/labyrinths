namespace Labyrinths.Models;

public class Cell(int x, int y, CellType type)
{
    public int X { get; } = x;
    public int Y { get; } = y;

    public bool IsVisited { get; private set; }
    public CellType Type { get; private set; } = type;

    public char GetTypeSymbol()
    {
        return Type.ToSymbol();
    }

    public void MarkAsPath() => Type = CellType.Path;
    public void MarkAsWall() => Type = CellType.Wall;
    public void MarkAsStart() => Type = CellType.Start;
    public void MarkAsEnd() => Type = CellType.End;
    public void MarkAsEmpty() => Type = CellType.Empty;
    public void MarkAsVisited() => IsVisited = true;
}