using System.Collections.Generic;

namespace Labyrinths.Models;

public class Path(List<Cell> cells)
{
    public bool Exists => Cells.Count > 0;

    public List<Cell> Cells { get; } = cells;

    public static Path Empty => new Path(new List<Cell>());
}