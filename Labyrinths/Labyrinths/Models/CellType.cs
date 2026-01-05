namespace Labyrinths.Models;


public record CellType
{
    public bool IsWall { get; private init; }
    public bool IsEnd { get; private init; }
    public bool IsStart { get; private init; }
    public bool IsPath { get; init; }

    public static CellType Wall { get; } = new() { IsWall = true };
    public static CellType End { get; } = new() { IsEnd = true };
    public static CellType Start { get; } = new() { IsStart = true };
    public static CellType Path { get; } = new() { IsPath = true };
    public static CellType Empty { get; } = new() { IsWall = false };

    public char ToSymbol()
    {
        if (IsWall)
        {
            return '#';
        }
        if (IsPath)
        {
            return '.';
        }
        if (IsStart)
        {
            return 'O';
        }
        if (IsEnd)
        {
            return 'X';
        }
        return ' ';
    }
}