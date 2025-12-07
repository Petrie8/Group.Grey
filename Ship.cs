using CS3110_Module8_GroupGrey;

public class Ship
{
    public int Row { get; }
    public int Col { get; }
    public int Length { get; }
    public bool Horizontal { get; }

    public Ship(int row, int col, int length, bool horizontal)
    {
        Row = row;
        Col = col;
        Length = length;
        Horizontal = horizontal;
    }

    // Checks if all ship cells are hit on the grid
    public bool IsSunk(CellState[,] grid)
    {
        if (Horizontal)
        {
            for (int c = Col; c < Col + Length; c++)
            {
                if (grid[Row, c] != CellState.Hit)
                    return false;
            }
        }
        else
        {
            for (int r = Row; r < Row + Length; r++)
            {
                if (grid[r, Col] != CellState.Hit)
                    return false;
            }
        }

        return true;
    }

}