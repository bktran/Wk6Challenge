namespace Wk6Challenge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] matrix = new int[,] 
            { 
                { 1, 2, 3 }, 
                { 4, 5, 6 }, 
                { 7, 8, 9 } 
            };

            int[,] matrix2 = new int[,]
            {
                { 5, 1, 9, 11 },
                { 2, 4, 8, 10 },
                { 13,3, 6, 7 },
                { 15,14,12,16}
            };

            Rotate90(matrix);
            DisplayMatrix(matrix);

            Console.WriteLine();
            Rotate90(matrix2);
            DisplayMatrix(matrix2);
        }

        public static void Rotate90(int[,] matrix)
        {
            int left = 0;
            int right = matrix.GetLength(0) - 1;

            while (left < right)
            {
                for (int i = 0; i < right - left ; i++)//iterate each row from left to right
                {
                    int top = left;
                    int bottom = right;

                    //save value 
                    int topLeft = matrix[top, left + i];

                    //move bottom left to top left
                    matrix[top, left + i] = matrix[bottom - i, left];

                    //move bottom right to bottom left
                    matrix[bottom - i, left] = matrix[bottom, right - i];

                    //move top left to bottom right
                    matrix[bottom, right - i] = matrix[top + i, right];

                    //move top left to top right
                    matrix[top + i, right] = topLeft;

                }
                right--;
                left++;
            }
        }
        public static void DisplayMatrix(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    Console.Write($"{matrix[r, c]}  ");
                }
                Console.WriteLine();
            }

        }
    }
}
