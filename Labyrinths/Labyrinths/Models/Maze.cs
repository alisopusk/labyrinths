using System;
using System.Collections.Generic;

namespace Labyrinths.Models;

public class Maze
{
    private Cell[,] Grid { get; }
    public int Width { get; }
    public int Height { get; }

    public Maze(int width, int height)
    {
        if (width < 3 || height < 3)
        {
            throw new ArgumentException("Maze dimensions must be at least 3x3.");
        }
        Width = width;
        Height = height;
        Grid = new Cell[width, height];

        InitializeGrid();
    }

    private void InitializeGrid()
    {
        for (var x = 0; x < Width; ++x)
        {
            for (var y = 0; y < Height; ++y)
            {
                Grid[x, y] = new Cell(x, y, CellType.Wall);
            }
        }
    }

    public Cell GetCell(int x, int y)
    {
        return Grid[x, y];
    }

    public bool IsWithin(int x, int y)
    {
        return x >= 0 && x < Width && y >= 0 && y < Height;
    }

    public IEnumerable<Cell> GetNeighbours(Cell cell, int step = 1)
    {
        var directions = new[] { (step, 0), (0, step), (0, -step), (-step, 0) };
        foreach (var (dx, dy) in directions)
        {
            var x = cell.X + dx;
            var y = cell.Y + dy;
            if (IsWithin(x, y))
            {
                yield return Grid[x, y];
            }
        }
    }
}