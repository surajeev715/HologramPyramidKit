using System;

//Which cells of a flat grid hold a cube. Column 0 is on the left, row 0 at the bottom.
public class VoxelGrid
{
    private readonly bool[] _filled;

    public int Columns { get; }
    public int Rows { get; }

    public VoxelGrid(int columns, int rows)
    {
        Columns = Math.Max(columns, 0);
        Rows = Math.Max(rows, 0);
        _filled = new bool[Columns * Rows];
    }

    public bool IsFilled(int column, int row)
    {
        if (!Contains(column, row))
        {
            return false;
        }
        return _filled[row * Columns + column];
    }

    public void SetFilled(int column, int row, bool filled)
    {
        if (Contains(column, row))
        {
            _filled[row * Columns + column] = filled;
        }
    }

    private bool Contains(int column, int row)
    {
        return column >= 0 && row >= 0 && column < Columns && row < Rows;
    }
}
