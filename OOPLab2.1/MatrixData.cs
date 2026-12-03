using System;
using System.Globalization;

namespace OOPLab2._1
{
    public partial class MyMatrix
    {
        protected double[,] Matrix;

        partial void OnMatrixChanged();

        public int Height
        {
            get
            {
                return Matrix.GetLength(0);
            }
        }

        public int Width
        {
            get
            {
                return Matrix.GetLength(1);
            }
        }

        public double this[int i, int k]
        {
            get
            {
                return Matrix[i, k];
            }
            set
            {
                Matrix[i, k] = value;
                OnMatrixChanged();
            }
        }

        public MyMatrix(MyMatrix other)
        {
            Matrix = (double[,])other.Matrix.Clone();
            OnMatrixChanged();
        }

        public MyMatrix(double[,] a)
        {
            Matrix = (double[,])a.Clone();
            OnMatrixChanged();
        }

        public MyMatrix(double[][] a)
        {
            if (!IsRectangle(a))
            {
                throw new ArgumentException("Зубчастий масив не є прямокутним");
            }

            Matrix = new double[a.Length, a[0].Length];
            for (int i = 0; i < a.Length; i++)
            {
                for (int k = 0; k < a[i].Length; k++)
                {
                    Matrix[i, k] = a[i][k];
                }
            }
            OnMatrixChanged();
        }

        public MyMatrix(string[] a)
        {
            char[] sep = { ' ', '\t' };
            string[] firstRow = a[0].Split(sep, StringSplitOptions.RemoveEmptyEntries);
            Matrix = new double[a.Length, firstRow.Length];

            for (int i = 0; i < a.Length; i++)
            {
                string[] row = a[i].Split(sep, StringSplitOptions.RemoveEmptyEntries);
                if (row.Length != firstRow.Length)
                {
                    throw new ArgumentException("Рядки різної довжини");
                }

                for (int k = 0; k < row.Length; k++)
                {
                    Matrix[i, k] = double.Parse(row[k]);
                }
            }
            OnMatrixChanged();
        }

        public MyMatrix(string a)
        {
            string[] lines = a.Trim().Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            Matrix = new MyMatrix(lines).Matrix;
            OnMatrixChanged();
        }

        public int GetHeight()
        {
            return Matrix.GetLength(0);
        }

        public int GetWidth()
        {
            return Matrix.GetLength(1);
        }

        public double GetNum(int i, int k)
        {
            return Matrix[i, k];
        }

        public void SetNum(int i, int k, double num)
        {
            Matrix[i, k] = num;
            OnMatrixChanged();
        }

        public override string ToString()
        {
            string result = "";
            for (int i = 0; i < Matrix.GetLength(0); i++)
            {
                for (int k = 0; k < Matrix.GetLength(1); k++)
                {
                    result += Matrix[i, k] + "\t";
                }
                result += "\n";
            }
            return result;
        }

        public bool IsRectangle(double[][] a)
        {
            if (a == null || a.Length == 0 || a[0] == null)
            {
                return false;
            }

            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] == null || a[i].Length != a[0].Length)
                {
                    return false;
                }
            }
            return true;
        }
    }
}