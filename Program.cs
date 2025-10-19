using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 3

            //string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            //Console.Write("Enter key: ");
            //int key = int.Parse(Console.ReadLine());
            //Console.Write("Enter word: ");
            //string word = Console.ReadLine();
            //string newString = "";
            //for (int i = 0; i < word.Length; i++)
            //{
            //    char let = char.ToUpper(word[i]);
            //    char letter = letters[(letters.IndexOf(let) + key) % letters.Length];
            //    if (char.IsLower(word[i]))
            //    {
            //        letter = char.ToLower(letter);
            //    }
            //    newString += letter;
            //}
            //Console.WriteLine(newString);

            // 4

            int[,] matrix = new int[4, 4] {
                {1, 2, 3, 4},
                {5, 6, 7, 8},
                {9, 10, 11, 12},
                {13, 14, 15, 16}
            };

            int[,] matrix_1 = new int[4, 4] {
                {1, 2, 3, 4},
                {5, 6, 7, 8},
                {9, 10, 11, 12},
                {13, 14, 15, 16}
            };

            multiplyMatrixOnNumber(matrix, 3);

            int[,] matrix_2 = sumMatrices(matrix, matrix_1);

            printMatrix(matrix);
            Console.WriteLine();
            printMatrix(matrix_2);
            Console.WriteLine();

            int[,] colMatrix = new int[3, 2] {
                { 1, 2},
                { 3, 4},
                { 4, 5},
            };

            int[,] rowMatrix = new int[2, 3] {
                {1, 2, 3 },
                { 4, 5, 6},
            };

            int[,] mulMatrix = matricesProduct(colMatrix, rowMatrix);
            Console.WriteLine();
            printMatrix(mulMatrix);
        }

        static void multiplyMatrixOnNumber(int[,] matrix, int number)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    matrix[i, j] *= number;
                }
            }
        }

        static int[,] sumMatrices(int[,] matrix_1, int[,] matrix_2)
        {

            if (matrix_1.GetLength(0) != matrix_2.GetLength(0) && matrix_1.GetLength(1) != matrix_1.GetLength(1))
            {
                Console.WriteLine("Imposible sum matrices width differnt size");
                return new int[,] { { } };
            }

            int size = matrix_1.GetLength(0);

            int[,] newMatrix = new int[size, size];

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    newMatrix[i, j] = matrix_1[i, j] + matrix_2[i, j];
                }
            }

            return newMatrix;
        }

        static int[,] matricesProduct(int[,] matrix_1, int[,] matrix_2)
        {
            int[,] newMatrix = new int[matrix_1.GetLength(0), matrix_2.GetLength(1)];

            for (int i = 0; i < matrix_1.GetLength(0); i++)
            {
                for (int j = 0; j < matrix_2.GetLength(1); j++)
                {
                    int sum = 0;
                    for (int k = 0; k < matrix_1.GetLength(1); k++)
                    {
                        sum += matrix_1[i, k] * matrix_2[k, j];
                    }
                    newMatrix[i, j] = sum;
                }
            }

            return newMatrix;
        }

        static void printMatrix(int[,] matrix)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write(matrix[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
