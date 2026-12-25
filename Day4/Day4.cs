using System;
using System.IO;

class Day4
{
    static void Main()
    {
        int[,] directions = new int[,]
        {
            { 0, 1 }, // Right
            { 0, -1 }, // Left
            { 1, 0 }, // Down
            { -1, 0 }, // Up
            { 1, 1 }, // Down-Right Diagonal
            { -1, -1 }, // Up-Left Diagonal
            { 1, -1 }, // Down-Left Diagonal
            { -1, 1 } // Up-Right Diagonal
        };

        // int[,] directionsMas = new int[,]
        // {
        //     { 1, 1 }, // Down-Right Diagonal
        //     { -1, -1 }, // Up-Left Diagonal
        //     { 1, -1 }, // Down-Left Diagonal
        //     { -1, 1 } // Up-Right Diagonal
        // };

        string targetedWord = "XMAS";
        string targetedWordTwo = "MAS";


        string input = File.ReadAllText("../AdventOfCode2024/Day4/input.txt");

        string[] lines = input.Split('\n');


        Console.WriteLine($"XMAS: {IsXmas(directions, lines, targetedWord)}");
        // Console.WriteLine($"MAS.TEST: {IsMasTest(directions, lines, targetedWordTwo)}");
        Console.WriteLine($"X-MAS: {IsX_MAS(lines)}");
        // Console.WriteLine($"X-MAS: {IsMasInX(lines)}");
        // Console.WriteLine($"X-MAS Count: {CountXMAS(lines)}");





    }

    static int IsXmas(int[,] directions, string[] lines, string targetedWord)
    {
        int rows = lines.Length;
        int cols = lines[0].Length;

        int count = 0;

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                for (int direction = 0; direction < directions.GetLength(0); direction++)
                {
                    int dx = directions[direction, 0];
                    // Console.WriteLine($"DX = {dx}");
                    int dy = directions[direction, 1];
                    // Console.WriteLine($"DY = {dy}");


                    bool isMatch = true;

                    for (int k = 0; k < targetedWord.Length; k++)
                    {
                        int newRow = row + k * dx;
                        int newCol = col + k * dy;


                        if (newRow < 0 || newRow >= rows || newCol < 0 || newCol >= lines[newRow].Length)
                        {
                            isMatch = false;
                            break;
                        }

                        if (lines[newRow][newCol] != targetedWord[k])
                        {
                            isMatch = false;
                            break;
                        }
                    }

                    if (isMatch)
                    {
                        count++;
                    }
                }
            }
        }


        return count;
    }


    static int IsX_MAS(string[] lines)
    {
        int rows = lines.Length;
        int cols = lines[0].Length;
        int count = 0;

        for (int row = 1; row < rows-1; row++)
        {
            for (int col = 1; col < cols-1; col++)
            {
                bool isMatch = false;
                if (lines[row][col] == 'A')
                {
                    
                    // Console.WriteLine($"Row: {row}, Col: {col}");
                    // Console.WriteLine(lines[row][col]);
                    // Console.WriteLine($"Row-1 Col-1:: {lines[row - 1][col - 1]}");
                    // Console.WriteLine($"Row+1 Col+1:: {lines[row + 1][col + 1]}");
                    // Console.WriteLine($"Row-1 Col+1:: {lines[row - 1][col + 1]}");
                    // Console.WriteLine($"Row+1 Col-1:: {lines[row + 1][col - 1]}");
                    
                    
                    if ((lines[row - 1][col - 1] == 'M' && lines[row + 1][col + 1] == 'S') || 
                        (lines[row - 1][col - 1] == 'S' && lines[row + 1][col + 1] == 'M'))
                    {
                        if ((lines[row - 1][col + 1] == 'M' && lines[row + 1][col - 1] == 'S') ||
                            (lines[row - 1][col + 1] == 'S' && lines[row + 1][col - 1] == 'M'))
                        {
                            isMatch = true;
                        }
                    }
                }
                
                if (isMatch)
                {
                    count++;
                }

            }
        }

        return count;
    }















//     static int IsMasInX(string[] lines)
//     {
//         int rows = lines.Length;
//         int cols = lines[0].Length;
//     
//         int count = 0;
//     
//         for (int row = 0; row < rows; row++)
//         {
//             for (int col = 0; col < cols; col++)
//             {
//                 if (IsXPattern(lines, row, col))
//                 {
//                     count++;
//                 }
//             }
//         }
//         return count;
//     }
//     
//     
//     static bool IsXPattern(string[] lines, int row, int col)
//     {
//         int rows = lines.Length;
//         int cols = lines[0].Length;
//         
//         // Ensure the "X" pattern stays within the grid bounds
//         if (row - 1 < 0 || row + 1 >= rows || col - 1 < 0 || col + 1 >= cols)
//             return false;
//
//         Console.WriteLine( lines[row - 1][col - 1]);
//         
//         // Check diagonal positions for "M", "A", and "S"
//         bool result =
//             lines[row - 1][col - 1] == 'M' && // Top-Left "M"
//             lines[row + 1][col + 1] == 'S' && // Bottom-Right "S"
//             lines[row][col] == 'A' &&         // Center "A"
//             lines[row + 1][col - 1] == 'M' && // Bottom-Left "M"
//             lines[row - 1][col + 1] == 'S';   // Top-Right "S"
//
//         return result;
//     }
//
// 
}   