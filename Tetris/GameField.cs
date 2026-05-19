using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tetris
{
    internal class GameField
    {
        public int[,] grid;

        public GameField(int width, int height)
        {
            grid = new int[height, width];
        }

        public void Draw()          //Отрисовка
        {
            Console.SetCursorPosition(0, 0);
            for (int y = 0; y < grid.GetLength(0); y++)
            {
                char[] line = new char[grid.GetLength(1)];
                for (int x = 0; x < grid.GetLength(1); x++)
                {
                    line[x] = grid[y, x] == 1 ? '#' : '.';
                }
                Console.WriteLine(new string(line));
            }
        }
        public bool IsGameOver()
        {
            for (int x = 0; x < grid.GetLength(1); x++)
            {
                if (grid[0, x] == 1)
                    return true;
            }
            return false;
        }
    }
}
