using System;
using System.Collections.Generic;
using System.Threading;
using CS3110_Module8_GroupGrey;

class Program
{
    static void Main()
    {
        int rows = 8, cols = 8;
        var shipLengths = new int[] { 4, 3, 3, 2 }; // example

        IPlayer player1 = new SmartPlayer();
        IPlayer player2 = new RandomPlayer();

        // Initialize players
        player1.Initialize(rows, cols, shipLengths);
        player2.Initialize(rows, cols, shipLengths);

        // Place ships
        var shipsP1 = player1.PlaceShips();
        var shipsP2 = player2.PlaceShips();

        // Create boards
        var gridP1 = new CellState[rows, cols];
        var gridP2 = new CellState[rows, cols];

        foreach (var s in shipsP1) PlaceShipOnGrid(gridP1, s);
        foreach (var s in shipsP2) PlaceShipOnGrid(gridP2, s);

        bool gameOver = false;
        int turn = 0;

        while (!gameOver)
        {
            // Player 1 turn
            gameOver = TakeTurn(player1, gridP2, "Player 1", "Player 2") || gameOver;
            if (gameOver) break;

            // Player 2 turn
            gameOver = TakeTurn(player2, gridP1, "Player 2", "Player 1") || gameOver;

            turn++;
            Thread.Sleep(500);
            Console.Clear();
        }

        Console.WriteLine("Game Over!");
    }

    static bool TakeTurn(IPlayer shooter, CellState[,] opponentGrid, string shooterName, string targetName)
    {
        var (r, c) = shooter.GetNextShot();

        bool hit = false;
        if (opponentGrid[r, c] == CellState.Ship)
        {
            opponentGrid[r, c] = CellState.Hit;
            hit = true;
        }
        else if (opponentGrid[r, c] == CellState.Unknown)
        {
            opponentGrid[r, c] = CellState.Miss;
        }

        // Notify shooter
        shooter.ProcessShotResult(r, c, hit ? ShotResult.Hit : ShotResult.Miss);

        Console.WriteLine($"{shooterName} fires at ({r},{c}) -> {(hit ? "HIT!" : "MISS")}");

        // Print boards side by side
        Console.WriteLine();
        PrintBoards(opponentGrid, shooterName, targetName);

        // Check win
        bool allSunk = true;
        foreach (var cell in opponentGrid)
            if (cell == CellState.Ship) allSunk = false;

        if (allSunk)
        {
            Console.WriteLine($"{shooterName} wins!");
            return true;
        }

        return false;
    }

    static void PlaceShipOnGrid(CellState[,] grid, ShipPlacement s)
    {
        if (s.Horizontal)
        {
            for (int i = 0; i < s.Length; i++)
                grid[s.Row, s.Col + i] = CellState.Ship;
        }
        else
        {
            for (int i = 0; i < s.Length; i++)
                grid[s.Row + i, s.Col] = CellState.Ship;
        }
    }

    static void PrintBoards(CellState[,] opponentGrid, string shooterName, string targetName)
    {
        int rows = opponentGrid.GetLength(0);
        int cols = opponentGrid.GetLength(1);

        Console.WriteLine($"{shooterName}'s view of {targetName}'s board:");

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                switch (opponentGrid[r, c])
                {
                    case CellState.Unknown:
                    case CellState.Ship: // hide ships until hit
                        Console.Write("~ ");
                        break;
                    case CellState.Miss:
                        Console.Write("O ");
                        break;
                    case CellState.Hit:
                        Console.Write("X ");
                        break;
                }
            }
            Console.WriteLine();
        }

        Console.WriteLine("(Legend: ~ = unknown/water, O = miss, X = hit)\n");
    }
}
