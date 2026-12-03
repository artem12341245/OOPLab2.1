using System;
using System.Text;

namespace OOPLab2._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            double[,] input1 =
            {
                { 3, 8, 9 },
                { 7, 6, 3 },
                { 2, 1, 55 }
            };
            MyMatrix matrix1 = new MyMatrix(input1);
            Console.WriteLine("Матриця з double[,]:\n" + matrix1);

            double[][] input2 =
            {
                new double[] { 1, 2, 3 },
                new double[] { 4, 5, 3 },
                new double[] { 6, 7, 9 }
            };
            MyMatrix matrix2 = new MyMatrix(input2);
            Console.WriteLine("Матриця з double[][]:\n" + matrix2);

            string[] input3 =
            {
                "3 4 5",
                "55 66 77",
                "2 55 -89"
            };
            MyMatrix matrix3 = new MyMatrix(input3);
            Console.WriteLine("Матриця з string[]:\n" + matrix3);

            string input4 = "3 5 6\n7 -9 22\n99 23 44";
            MyMatrix matrix4 = new MyMatrix(input4);
            Console.WriteLine("Матриця з string:\n" + matrix4);

            MyMatrix copyOfMatrix1 = new MyMatrix(matrix1);
            Console.WriteLine("Копія matrix1:\n" + copyOfMatrix1);

            MyMatrix fromToString = new MyMatrix(matrix1.ToString());
            Console.WriteLine("Матриця з ToString():\n" + fromToString);

            Console.WriteLine("Height: " + matrix1.Height + ", GetHeight(): " + matrix1.GetHeight());
            Console.WriteLine("Width: " + matrix1.Width + ", GetWidth(): " + matrix1.GetWidth());
            Console.WriteLine("Елемент [0, 1]: " + matrix1[0, 1]);
            Console.WriteLine("Елемент [1, 2] через GetNum: " + matrix1.GetNum(1, 2));

            matrix1[0, 1] = 100;
            matrix1.SetNum(1, 2, 200);
            Console.WriteLine("Після зміни елементів:\n" + matrix1);

            MyMatrix sum = matrix3 + matrix4;
            Console.WriteLine("matrix3 + matrix4:\n" + sum);

            MyMatrix prod = matrix2 * matrix3;
            Console.WriteLine("matrix2 * matrix3:\n" + prod);

            MyMatrix rect = new MyMatrix("1 2 3\n4 5 6");
            Console.WriteLine("Початкова 2x3:\n" + rect);
            Console.WriteLine("GetTransponedCopy():\n" + rect.GetTransponedCopy());

            rect.TransponeMe();
            Console.WriteLine("Після TransponeMe():\n" + rect);

            Console.WriteLine("Визначник matrix2: " + matrix2.CalcDeterminant());
            Console.WriteLine("Визначник matrix2 вдруге (з кешу): " + matrix2.CalcDeterminant());
            matrix2[0, 0] = 10;
            Console.WriteLine("Визначник matrix2 після зміни елемента: " + matrix2.CalcDeterminant());
        }
    }
}