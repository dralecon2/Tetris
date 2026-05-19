using System;
using System.Collections.Generic;
using System.Threading;

namespace Tetris
{
    class Program
    {
        // Список всех возможных фигур
        static List<int[,]> tetrominoes = new List<int[,]>
        {
            new int[,] { {1,1,1,1} },                         // I
            new int[,] { {1,1}, {1,1} },                      // O
            new int[,] { {0,1,0}, {1,1,1} },                  // T
            new int[,] { {1,0,0}, {1,1,1} },                  // J
            new int[,] { {0,0,1}, {1,1,1} },                  // L
            new int[,] { {0,1,1}, {1,1,0} },                  // S
            new int[,] { {1,1,0}, {0,1,1} }                   // Z
        };

        static Random rnd = new Random();
        static GameField field;
        static Tetromino currentPiece;
        static DateTime lastFallTime;
        const int fallIntervalMs = 500; // фигура падает каждые полсекунды

        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            field = new GameField(10, 20);
            SpawnNewPiece();
            lastFallTime = DateTime.Now;

            while (true)
            {
                if ((DateTime.Now - lastFallTime).TotalMilliseconds >= fallIntervalMs)     // Автоматическое падение по таймеру
                {
                    lastFallTime = DateTime.Now;
                    if (CanMove(0, 1)) currentPiece.MoveDown();
                    else FixPiece();
                }

                Render();   // Отрисовка поля с фигурой

                if (field.IsGameOver())                // Проверка конца игры
                {
                    Console.SetCursorPosition(0, field.grid.GetLength(0) + 1);
                    Console.WriteLine("Игра окончена! Нажмите Enter для новой игры...");
                    Console.ReadLine();
                    Console.Clear();
                    field = new GameField(10, 20);
                    SpawnNewPiece();
                    lastFallTime = DateTime.Now;
                    continue;
                }

                if (Console.KeyAvailable)                   // Управление
                {
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    switch (key.Key)
                    {
                        case ConsoleKey.LeftArrow: if (CanMove(-1, 0)) currentPiece.MoveLeft(); break;
                        case ConsoleKey.RightArrow: if (CanMove(1, 0)) currentPiece.MoveRight(); break;
                        case ConsoleKey.DownArrow: if (CanMove(0, 1)) currentPiece.MoveDown(); else FixPiece(); break;
                        case ConsoleKey.UpArrow:
                            Tetromino temp = new Tetromino(currentPiece.Shape);
                            temp.X = currentPiece.X;
                            temp.Y = currentPiece.Y;
                            temp.Rotate();
                            if (!Collides(temp)) currentPiece.Rotate();
                            break;
                        case ConsoleKey.Escape: return;
                    }
                }

                Thread.Sleep(20);
            }
        }

        static void SpawnNewPiece()         // Создаёт новую случайную фигуру в верхней части поля
        {
            int index = rnd.Next(tetrominoes.Count);
            currentPiece = new Tetromino(tetrominoes[index]);
            currentPiece.X = (field.grid.GetLength(1) - currentPiece.Shape.GetLength(1)) / 2;
            currentPiece.Y = 0;
        }

        static bool CanMove(int dx, int dy)         // Проверяет, может ли текущая фигура сдвинуться на (dx, dy)
        {
            Tetromino temp = new Tetromino(currentPiece.Shape);
            temp.X = currentPiece.X + dx;
            temp.Y = currentPiece.Y + dy;
            return !Collides(temp);
        }

        static bool Collides(Tetromino piece)           // Проверяет коллизию фигуры с границами и другими блоками
        {
            for (int y = 0; y < piece.Shape.GetLength(0); y++)
            {
                for (int x = 0; x < piece.Shape.GetLength(1); x++)
                {
                    if (piece.Shape[y, x] == 0) continue;
                    int newX = piece.X + x;
                    int newY = piece.Y + y;
                    if (newX < 0 || newX >= field.grid.GetLength(1) ||
                        newY >= field.grid.GetLength(0))
                        return true;
                    if (newY >= 0 && field.grid[newY, newX] == 1)
                        return true;
                }
            }
            return false;
        }

        static void FixPiece()       // Фиксирует фигуру на поле
        {
            for (int y = 0; y < currentPiece.Shape.GetLength(0); y++)
            {
                for (int x = 0; x < currentPiece.Shape.GetLength(1); x++)
                {
                    if (currentPiece.Shape[y, x] == 1)
                    {
                        int fieldX = currentPiece.X + x;
                        int fieldY = currentPiece.Y + y;
                        if (fieldY >= 0 && fieldY < field.grid.GetLength(0) &&
                            fieldX >= 0 && fieldX < field.grid.GetLength(1))
                            field.grid[fieldY, fieldX] = 1;
                    }
                }
            }

            RemoveFullLines();
            SpawnNewPiece();
            lastFallTime = DateTime.Now;
        }

        static void RemoveFullLines()           // Удаляет все полностью заполненные строки, сдвигает остальное вниз
        {
            int height = field.grid.GetLength(0);
            int width = field.grid.GetLength(1);
            for (int y = height - 1; y >= 0; y--)
            {
                bool full = true;
                for (int x = 0; x < width; x++)
                    if (field.grid[y, x] == 0) { full = false; break; }
                if (full)
                {
                    for (int row = y; row > 0; row--)                      // Сдвигаем все строки вниз
                        for (int x = 0; x < width; x++)
                            field.grid[row, x] = field.grid[row - 1, x];
                    for (int x = 0; x < width; x++) field.grid[0, x] = 0;                  
                    y++;
                }
            }
        }
        static void Render()
        {
            int height = field.grid.GetLength(0);
            int width = field.grid.GetLength(1);
            Console.SetCursorPosition(0, 0);
            int[,] display = new int[height, width];           
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    display[y, x] = field.grid[y, x];

            if (currentPiece != null)
            {
                for (int y = 0; y < currentPiece.Shape.GetLength(0); y++)
                {
                    for (int x = 0; x < currentPiece.Shape.GetLength(1); x++)
                    {
                        if (currentPiece.Shape[y, x] == 1)
                        {
                            int drawX = currentPiece.X + x;
                            int drawY = currentPiece.Y + y;
                            if (drawX >= 0 && drawX < width && drawY >= 0 && drawY < height)
                                display[drawY, drawX] = 1;
                        }
                    }
                }
            }

            for (int y = 0; y < height; y++)
            {
                char[] line = new char[width];
                for (int x = 0; x < width; x++)
                    line[x] = display[y, x] == 1 ? '#' : '.';
                Console.WriteLine(new string(line));
            }
        }
    }
}