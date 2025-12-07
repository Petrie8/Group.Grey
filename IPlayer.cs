using System.Collections.Generic;

namespace CS3110_Module8_GroupGrey
{
    public enum ShotResult { Miss, Hit, Sunk, Invalid }

    public class ShipPlacement
    {
        public int Row;
        public int Col;
        public bool Horizontal;
        public int Length;
        public ShipPlacement(int r, int c, bool horizontal, int length)
        {
            Row = r; Col = c; Horizontal = horizontal; Length = length;
        }
    }

    public interface IPlayer
    {
        string Name { get; }
        void Initialize(int rows, int cols, IList<int> shipLengths);
        IList<ShipPlacement> PlaceShips();
        (int row, int col) GetNextShot();
        void ProcessShotResult(int row, int col, ShotResult result);
        void Reset(); // optional, called between games
    }
}
