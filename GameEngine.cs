using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CS3110_Module8_GroupGrey
{
    public class GameEngine
    {
        private readonly int _rows, _cols;
        private readonly IList<int> _shipLengths;

        // Boards: true where ship exists
        private bool[,] _boardP1;
        private bool[,] _boardP2;
        private int[,] _damageP1; // counts of hits per cell not needed; store hits as bool
        private int[,] _damageP2;

        public GameEngine(int rows, int cols, IList<int> shipLengths)
        {
            _rows = rows; _cols = cols; _shipLengths = shipLengths;
        }

        // returns winner name
        public string RunGame(IPlayer p1, IPlayer p2, bool verbose = true)
        {
            // initialize players
            p1.Initialize(_rows, _cols, _shipLengths);
            p2.Initialize(_rows, _cols, _shipLengths);

            // place ships
            var pl1 = p1.PlaceShips();
            var pl2 = p2.PlaceShips();

            _boardP1 = BuildBoard(pl1);
            _boardP2 = BuildBoard(pl2);

            _damageP1 = new int[_rows, _cols];
            _damageP2 = new int[_rows, _cols];

            p1.Reset();
            p2.Reset();

            int turn = 0;
            while (true)
            {
                // p1 fires at p2
                if (TakeTurn(p1, _boardP2, _damageP2, p2, verbose)) return p1.Name;
                // p2 fires at p1
                if (TakeTurn(p2, _boardP1, _damageP1, p1, verbose)) return p2.Name;

                turn++;
                if (turn > (_rows * _cols * 10)) // safety
                {
                    if (verbose) Console.WriteLine("Reached turn limit, declaring draw.");
                    return "Draw";
                }
            }
        }

        private bool TakeTurn(IPlayer shooter, bool[,] opponentBoard, int[,] opponentDamage, IPlayer opponentPlayer, bool verbose)
        {
            var shot = shooter.GetNextShot();
            int r = shot.row, c = shot.col;
            if (r < 0 || c < 0 || r >= _rows || c >= _cols)
            {
                if (verbose) Console.WriteLine($"{shooter.Name} fired invalid shot ({r},{c}). Treated as miss.");
                shooter.ProcessShotResult(r, c, ShotResult.Invalid);
                return false;
            }

            bool hit = opponentBoard[r, c];
            if (!hit)
            {
                opponentDamage[r, c] = 0;
                shooter.ProcessShotResult(r, c, ShotResult.Miss);
                if (verbose) Console.WriteLine($"{shooter.Name} fired ({r},{c}) -> MISS");
                return false;
            }
            else
            {
                // register hit
                opponentDamage[r, c] = 1;
                // check if the hit sinks a ship: detect by checking all placements overlap with damage
                bool sunk = IsShipSunkAt(opponentBoard, opponentDamage, r, c);
                shooter.ProcessShotResult(r, c, sunk ? ShotResult.Sunk : ShotResult.Hit);
                if (verbose) Console.WriteLine($"{shooter.Name} fired ({r},{c}) -> HIT{(sunk ? " & SUNK" : "")}");
                // check for all sunk
                if (AllShipsSunk(opponentBoard, opponentDamage))
                {
                    if (verbose) Console.WriteLine($"{shooter.Name} wins! All opponent ships sunk.");
                    return true;
                }
                return false;
            }
        }

        private bool[,] BuildBoard(IList<ShipPlacement> placements)
        {
            var b = new bool[_rows, _cols];
            foreach (var sp in placements)
            {
                int r = sp.Row, c = sp.Col;
                if (sp.Horizontal)
                {
                    for (int i = 0; i < sp.Length; i++)
                    {
                        if (r >= 0 && r < _rows && c + i >= 0 && c + i < _cols) b[r, c + i] = true;
                    }
                }
                else
                {
                    for (int i = 0; i < sp.Length; i++)
                    {
                        if (r + i >= 0 && r + i < _rows && c >= 0 && c < _cols) b[r + i, c] = true;
                    }
                }
            }
            return b;
        }

        private bool AllShipsSunk(bool[,] board, int[,] damage)
        {
            for (int r = 0; r < _rows; r++)
                for (int c = 0; c < _cols; c++)
                    if (board[r, c] && damage[r, c] == 0) return false;
            return true;
        }

        // Simple sunk test: treat any contiguous segment containing (r,c) that belongs to the same ship length as sunk if all its cells hit.
        // Because we don't have ship identity here, we approximate by checking connectivity along rows/cols for contiguous ship parts.
        private bool IsShipSunkAt(bool[,] board, int[,] damage, int r, int c)
        {
            // find full contiguous horizontal segment
            int left = c, right = c;
            while (left - 1 >= 0 && board[r, left - 1]) left--;
            while (right + 1 < _cols && board[r, right + 1]) right++;
            bool horizontalSegmentExists = right - left > 0;
            if (horizontalSegmentExists)
            {
                for (int i = left; i <= right; i++) if (damage[r, i] == 0) return false;
                return true;
            }

            // vertical
            int top = r, bottom = r;
            while (top - 1 >= 0 && board[top - 1, c]) top--;
            while (bottom + 1 < _rows && board[bottom + 1, c]) bottom++;
            if (bottom - top > 0)
            {
                for (int i = top; i <= bottom; i++) if (damage[i, c] == 0) return false;
                return true;
            }

            // single cell ship
            return damage[r, c] != 0;
        }
    }
}
