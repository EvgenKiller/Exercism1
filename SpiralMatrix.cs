using System;

public class SpiralMatrix
{
    public static int[,] GetMatrix(int size)
    {
        if (size <= 0)
            return new int[0, 0];

        int[,] matrix = new int[size, size];
        int value = 1;
        int top = 0, bottom = size - 1;
        int left = 0, right = size - 1;

        while (value <= size * size)
        {
            for (int i = left; i <= right && value <= size * size; i++)
            {
                matrix[top, i] = value++;
            }
            top++;

            for (int i = top; i <= bottom && value <= size * size; i++)
            {
                matrix[i, right] = value++;
            }
            right--;

            for (int i = right; i >= left && value <= size * size; i--)
            {
                matrix[bottom, i] = value++;
            }
            bottom--;

            for (int i = bottom; i >= top && value <= size * size; i--)
            {
                matrix[i, left] = value++;
            }
            left++;
        }

        return matrix;
    }
}