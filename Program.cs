//using System;

//namespace TicTacToe.GameLogic
//{
//    public enum CellState
//    {
//        Empty,
//        X,
//        O
//    }
//    public struct Board
//    {
//        private CellState[,] cells;
//        public Board(int dummy = 0)
//        {
//            cells = new CellState[3, 3];
//        }

//        public bool MakeMove(int x, int y, CellState player)
//        {
//            if (cells[x, y] == CellState.Empty)
//            {
//                cells[x, y] = player;
//                return true;
//            }
//            return false;
//        }

//        public CellState? CheckWinner()
//        {
//            for (int i = 0; i < 3; i++)
//            {
//                if (cells[i, 0] != CellState.Empty &&
//                    cells[i, 0] == cells[i, 1] &&
//                    cells[i, 1] == cells[i, 2])
//                {
//                    return cells[i, 0];
//                }

//                if (cells[0, i] != CellState.Empty &&
//                    cells[0, i] == cells[1, i] &&
//                    cells[1, i] == cells[2, i])
//                {
//                    return cells[0, i];
//                }
//            }
//            if (cells[0, 0] != CellState.Empty &&
//                cells[0, 0] == cells[1, 1] &&
//                cells[1, 1] == cells[2, 2])
//            {
//                return cells[0, 0];
//            }

//            if (cells[0, 2] != CellState.Empty &&
//                cells[0, 2] == cells[1, 1] &&
//                cells[1, 1] == cells[2, 0])
//            {
//                return cells[0, 2];
//            }

//            return null;
//        }
//        public bool IsFull()
//        {
//            for (int i = 0; i < 3; i++)
//                for (int j = 0; j < 3; j++)
//                    if (cells[i, j] == CellState.Empty)
//                        return false;

//            return true;
//        }
//        public void Print()
//        {
//            Console.WriteLine("\n   0   1   2");

//            for (int i = 0; i < 3; i++)
//            {
//                Console.Write(" " + i + " ");

//                for (int j = 0; j < 3; j++)
//                {
//                    char symbol;

//                    if (cells[i, j] == CellState.X) symbol = 'X';
//                    else if (cells[i, j] == CellState.O) symbol = 'O';
//                    else symbol = '.';

//                    Console.Write(" " + symbol + " ");
//                }

//                Console.WriteLine();
//            }
//        }
//    }
//    public class Game
//    {
//        private Board board;
//        private CellState currentPlayer;
//        private Random random;
//        public Game()
//        {
//            board = new Board(0);
//            random = new Random();
//            currentPlayer = random.Next(2) == 0 ? CellState.X : CellState.O;

//            Console.WriteLine("Game started ");
//            Console.WriteLine("First turn: " + currentPlayer + "\n");
//        }
//        public void Start()
//        {
//            while (true)
//            {
//                board.Print();
//                Console.WriteLine("\nCurrent turn: " + currentPlayer);

//                if (currentPlayer == CellState.X)
//                    PlayerMove();
//                else
//                    ComputerMove();

//                CellState? winner = board.CheckWinner();
//                if (winner != null)
//                {
//                    board.Print();
//                    Console.WriteLine("\nWinner: " + winner);
//                    break;
//                }

//                if (board.IsFull())
//                {
//                    board.Print();
//                    Console.WriteLine("\nDraw");
//                    break;
//                }

//                currentPlayer = currentPlayer == CellState.X ? CellState.O : CellState.X;
//            }
//        }
//        private void PlayerMove()
//        {
//            while (true)
//            {
//                Console.Write("Enter coordinates (row column): ");
//                string input = Console.ReadLine();
//                if (input == null) continue;

//                string[] parts = input.Split(' ');

//                int x, y;
//                if (parts.Length == 2 &&
//                    int.TryParse(parts[0], out x) &&
//                    int.TryParse(parts[1], out y) &&
//                    x >= 0 && x < 3 && y >= 0 && y < 3)
//                {
//                    if (board.MakeMove(x, y, CellState.X))
//                        break;

//                    Console.WriteLine("cell is already occupied");
//                }
//                else
//                {
//                    Console.WriteLine("invalid input! Try again  ");
//                }
//            }
//        }
//        private void ComputerMove()
//        {
//            Console.WriteLine("computer is making a move");

//            int x, y;
//            do
//            {
//                x = random.Next(3);
//                y = random.Next(3);
//            } while (!board.MakeMove(x, y, CellState.O));
//        }
//    }
//}
//namespace TicTacToe
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            GameLogic.Game game = new GameLogic.Game();
//            game.Start();

//            Console.WriteLine("\npress Enter to exit");
//            Console.ReadLine();
//        }
//    }
//}
