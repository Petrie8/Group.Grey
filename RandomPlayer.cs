using System;
using System.Collections.Generic;

namespace CS3110_Module8_GroupGrey
{
    public class RandomPlayer : IPlayer
    {
        private Random _rand = new Random();
        public string Name => "RandomPlayer";
        private int _rows, _cols;
        private IList<int> _shipLengths;
        private HashSet<(int row, int col)> _shots = new HashSet<(int row, int col)>();

        public void Initialize(int rows, int cols, IList<int> shipLengths)
        {
            _rows = rows; _cols = cols; _shipLengths = shipLengths;
            _shots.Clear();
        }

        public IList<ShipPlacement> PlaceShips()
        {
            var sp = new List<ShipPlacement>();
            bool[,] occ = new bool[_rows, _cols];
            foreach (int len in _shipLengths)
            {
                bool placed = false;
                for (int attempt = 0; attempt < 500 && !placed; attempt++)
                {
                    bool horizontal = _rand.Next(2) == 0;
                    int r = _rand.Next(_rows);
                    int c = _rand.Next(_cols);
                    if (horizontal)
                    {
                        if (c + len > _cols) continue;
                        bool ok = true;
                        for (int x = 0; x < len; x++) if (occ[r, c + x]) { ok = false; break; }
                        if (!ok) continue;
                        for (int x = 0; x < len; x++) occ[r, c + x] = true;
                        sp.Add(new ShipPlacement(r, c, true, len));
                        placed = true;
                    }
                    else
                    {
                        if (r + len > _rows) continue;
                        bool ok = true;
                        for (int x = 0; x < len; x++) if (occ[r + x, c]) { ok = false; break; }
                        if (!ok) continue;
                        for (int x = 0; x < len; x++) occ[r + x, c] = true;
                        sp.Add(new ShipPlacement(r, c, false, len));
                        placed = true;
                    }
                }
                if (!placed) sp.Add(new ShipPlacement(0, 0, true, len));
            }
            return sp;
        }

        public (int row, int col) GetNextShot()
        {
            while (true)
            {
                int r = _rand.Next(_rows), c = _rand.Next(_cols);
                if (!_shots.Contains((r, c))) { _shots.Add((r, c)); return (r, c); }
            }
        }

        public void ProcessShotResult(int row, int col, ShotResult result) { /* ignore */ }
        public void Reset() { _shots.Clear(); }
    }
}
