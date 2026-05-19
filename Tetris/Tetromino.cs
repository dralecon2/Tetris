namespace Tetris
{
    public class Tetromino
    {
        
        public int[,] Shape;        // Матрица фигуры

        public int X;   // Положение левого верхнего угла матрицы на поле
        public int Y;

        public Tetromino(int[,] shape)  // Конструктор
        {
            Shape = shape;
            X = 0;
            Y = 0;
        }
        public void MoveLeft()
        {
            X--;
        }

        public void MoveRight()
        {
            X++;
        }

        public void MoveDown()
        {
            Y++;
        }

        public void Rotate()
        {
            int oldHeight = Shape.GetLength(0); // Поворот на 90 по часовой
            int oldWidth = Shape.GetLength(1);
            int[,] rotated = new int[oldWidth, oldHeight];

            for (int y = 0; y < oldHeight; y++)
            {
                for (int x = 0; x < oldWidth; x++)
                {
                    rotated[x, oldHeight - 1 - y] = Shape[y, x];
                }
            }
            Shape = rotated;
        }
    }
}