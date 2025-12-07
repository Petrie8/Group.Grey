using System;
using System.Collections.Generic;

namespace CS3110_Module8_GroupGrey
{
    public enum CellState
    {
        Unknown,
        Miss,
        Hit,
        Ship
    }

    public class Grid
    {
        public int Size { get; }
        public CellState[,] Cells { get; }
        public List<Ship> Ships { get; }

        public Grid(int size)
        {
            Size = size;
            Cells = new CellState[size, size];
            Ships = new List<Ship>();
        }

        public CellState GetCell(int row, int col)
        {
            if (!IsInBounds(row, col))
                return CellState.Unknown;

            return Cells[row, col];
        }

        public bool IsInBounds(int row, int col)
        {
            return row >= 0 && row < Size && col >= 0 && col < Size;
        }

        public bool PlaceShip(int row, int col, int length, bool horizontal)
        {
            if (horizontal)
            {
                if (col + length > Size)
                    return false;

                for (int c = col; c < col + length; c++)
                    if (Cells[row, c] != CellState.Unknown)
                        return false;

                for (int c = col; c < col + length; c++)
                    Cells[row, c] = CellState.Ship;
            }
            else
            {
                if (row + length > Size)
                    return false;

                for (int r = row; r < row + length; r++)
                    if (Cells[r, col] != CellState.Unknown)
                        return false;

                for (int r = row; r < row + length; r++)
                    Cells[r, col] = CellState.Ship;
            }

            Ships.Add(new Ship(row, col, length, horizontal));
            return true;
        }

        public bool ApplyShot(int row, int col, out bool hit)
        {
            hit = false;

            if (!IsInBounds(row, col))
                return false;

            if (Cells[row, col] == CellState.Ship)
            {
                Cells[row, col] = CellState.Hit;
                hit = true;
                return true;
            }

            if (Cells[row, col] == CellState.Unknown)
                Cells[row, col] = CellState.Miss;

            return true;
        }

        public bool AllShipsSunk()
        {
            foreach (var ship in Ships)
                if (!ship.IsSunk(Cells))
                    return false;

            return true;
        }
    }

}