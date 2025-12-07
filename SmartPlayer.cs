using System;
using System.Collections.Generic;
using System.Linq;

namespace CS3110_Module8_GroupGrey
{
    public class SmartPlayer : IPlayer
    {
        private readonly Random _rand;
        public string Name { get; } = "SmartPlayer-HuntTarget-Grey";

        private int _rows, _cols;
        private IList<int> _shipLengths;
        private int[,] _boardState;               // -1 unknown, 0 miss, 1 hit, 2 sunk
        private int _parity = 2;
        private Queue<(int row, int col)> _targetQueue;
        private HashSet<(int row, int col)> _triedShots;

        public SmartPlayer() : this(Environment.TickCount) { }
        public SmartPlayer(int seed)
        {
            _rand = new Random(seed);
            _targetQueue = new Queue<(int row, int col)>();
            _triedShots = new HashSet<(int row, int col)>();
        }

        public void Initialize(int rows, int cols, IList<int> shipLengths)
        {
            _rows = rows; _cols = cols;
            _shipLengths = shipLengths.ToList();
            _boardState = new int[_rows, _cols];
            _targetQueue.Clear();
            _triedShots.Clear();
            int maxShip = _shipLengths.Count > 0 ? _shipLengths.Max() : 1;
            _parity = Math.Min(2, maxShip);
        }

        public IList<ShipPlacement> PlaceShips()
        {
            var placements = new List<ShipPlacement>();
            bool[,] occ = new bool[_rows, _cols];
            var ships = _shipLengths.OrderByDescending(x => x).ToList();

            foreach (int len in ships)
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
                        placements.Add(new ShipPlacement(r, c, true, len));
                        placed = true;
                    }
                    else
                    {
                        if (r + len > _rows) continue;
                        bool ok = true;
                        for (int x = 0; x < len; x++) if (occ[r + x, c]) { ok = false; break; }
                        if (!ok) continue;
                        for (int x = 0; x < len; x++) occ[r + x, c] = true;
                        placements.Add(new ShipPlacement(r, c, false, len));
                        placed = true;
                    }
                }

                if (!placed)
                {
                    // fallback: deterministic scan for first-fit
                    bool fallbackPlaced = false;
                    for (int r = 0; r < _rows && !fallbackPlaced; r++)
                    {
                        for (int c = 0; c < _cols && !fallbackPlaced; c++)
                        {
                            if (c + len <= _cols)
                            {
                                bool ok = true;
                                for (int x = 0; x < len; x++) if (occ[r, c + x]) { ok = false; break; }
                                if (ok)
                                {
                                    for (int x = 0; x < len; x++) occ[r, c + x] = true;
                                    placements.Add(new ShipPlacement(r, c, true, len));
                                    fallbackPlaced = true;
                                    break;
                                }
                            }
                            if (r + len <= _rows)
                            {
                                bool ok = true;
                                for (int x = 0; x < len; x++) if (occ[r + x, c]) { ok = false; break; }
                                if (ok)
                                {
                                    for (int x = 0; x < len; x++) occ[r + x, c] = true;
                                    placements.Add(new ShipPlacement(r, c, false, len));
                                    fallbackPlaced = true;
                                    break;
                                }
                            }
                        }
                    }
                    if (!fallbackPlaced)
                    {
                        placements.Add(new ShipPlacement(0, 0, true, len));
                    }
                }
            }

            return placements;
        }

        public (int row, int col) GetNextShot()
        {
            // Target mode first
            while (_targetQueue.Count > 0)
            {
                var t = _targetQueue.Dequeue();
                if (IsValidShot(t.row, t.col)) { MarkTried(t.row, t.col); return (t.row, t.col); }
            }

            // Hunt mode with parity
            var candidates = new List<(int row, int col)>();
            for (int r = 0; r < _rows; r++)
            {
                for (int c = 0; c < _cols; c++)
                {
                    if (!IsValidShot(r, c)) continue;
                    if (_parity <= 1) { candidates.Add((r, c)); continue; }
                    if ((r + c) % 2 == 0) candidates.Add((r, c));
                }
            }

            if (candidates.Count == 0)
            {
                for (int r = 0; r < _rows; r++) for (int c = 0; c < _cols; c++) if (IsValidShot(r, c)) candidates.Add((r, c));
            }

            if (candidates.Count == 0) return (0, 0); // should not happen

            var choice = candidates[_rand.Next(candidates.Count)];
            MarkTried(choice.row, choice.col);
            return (choice.row, choice.col);
        }

        public void ProcessShotResult(int row, int col, ShotResult result)
        {
            switch (result)
            {
                case ShotResult.Miss:
                    _boardState[row, col] = 0;
                    break;
                case ShotResult.Hit:
                    _boardState[row, col] = 1;
                    EnqueueNeighbors(row, col);
                    break;
                case ShotResult.Sunk:
                    _boardState[row, col] = 2;
                    _targetQueue.Clear();
                    break;
                case ShotResult.Invalid:
                    _boardState[row, col] = -1;
                    break;
            }
        }

        public void Reset()
        {
            _boardState = new int[_rows, _cols];
            _targetQueue.Clear();
            _triedShots.Clear();
        }

        private bool IsValidShot(int r, int c)
        {
            if (r < 0 || c < 0 || r >= _rows || c >= _cols) return false;
            if (_triedShots.Contains((r, c))) return false;
            return true;
        }

        private void MarkTried(int r, int c) => _triedShots.Add((r, c));

        private void EnqueueNeighbors(int r, int c)
        {
            var neighbors = new List<(int row, int col)>
            {
                (r-1, c),
                (r+1, c),
                (r, c-1),
                (r, c+1)
            };
            // shuffle
            for (int i = neighbors.Count - 1; i >= 1; i--)
            {
                int j = _rand.Next(i + 1);
                var tmp = neighbors[j]; neighbors[j] = neighbors[i]; neighbors[i] = tmp;
            }
            foreach (var n in neighbors) if (IsValidShot(n.row, n.col)) _targetQueue.Enqueue(n);
        }
    }
}
