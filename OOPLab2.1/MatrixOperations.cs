using System;

namespace OOPLab2._1
{
    public partial class MyMatrix
    {
        protected double cachedDeterminant;
        protected bool hasCachedDeterminant;

        partial void OnMatrixChanged()
        {
            hasCachedDeterminant = false;
        }

        public static MyMatrix operator +(MyMatrix a, MyMatrix other)
        {
            if (a.Height == other.Height && a.Width == other.Width)
            {
                double[,] result = new double[a.Height, a.Width];
                for (int i = 0; i < a.Height; i++)
                {
                    for (int k = 0; k < a.Width; k++)
                    {
                        result[i, k] = a[i, k] + other[i, k];
                    }
                }
                return new MyMatrix(result);
            }
            throw new ArgumentException("Матриці не однакові за розміром");
        }

        public static MyMatrix operator *(MyMatrix a, MyMatrix other)
        {
            if (a.Width == other.Height)
            {
                double[,] result = new double[a.Height, other.Width];
                for (int i = 0; i < a.Height; i++)
                {
                    for (int k = 0; k < other.Width; k++)
                    {
                        double sum = 0;
                        for (int j = 0; j < a.Width; j++)
                        {
                            sum += a[i, j] * other[j, k];
                        }
                        result[i, k] = sum;
                    }
                }
                return new MyMatrix(result);
            }
            throw new ArgumentException("Кількість стовпчиків першої матриці не дорівнює кількості рядків другої");
        }

        protected double[,] GetTransponedArray()
        {
            int rows = Matrix.GetLength(0);
            int cols = Matrix.GetLength(1);
            double[,] result = new double[cols, rows];
            for (int i = 0; i < rows; i++)
            {
                for (int k = 0; k < cols; k++)
                {
                    result[k, i] = Matrix[i, k];
                }
            }
            return result;
        }

        public MyMatrix GetTransponedCopy()
        {
            return new MyMatrix(GetTransponedArray());
        }

        public void TransponeMe()
        {
            Matrix = GetTransponedArray();
            OnMatrixChanged();
        }

        public double CalcDeterminant()
        {
            if (Height != Width)
            {
                throw new InvalidOperationException("Визначник можна обчислити лише для квадратної матриці");
            }

            if (hasCachedDeterminant)
            {
                return cachedDeterminant;
            }

            int n = Height;
            double[,] copy = (double[,])Matrix.Clone();
            double det = 1;

            for (int col = 0; col < n; col++)
            {
                int pivot = col;
                for (int row = col + 1; row < n; row++)
                {
                    if (Math.Abs(copy[row, col]) > Math.Abs(copy[pivot, col]))
                    {
                        pivot = row;
                    }
                }

                if (copy[pivot, col] == 0)
                {
                    cachedDeterminant = 0;
                    hasCachedDeterminant = true;
                    return 0;
                }

                if (pivot != col)
                {
                    for (int k = col; k < n; k++)
                    {
                        double tmp = copy[col, k];
                        copy[col, k] = copy[pivot, k];
                        copy[pivot, k] = tmp;
                    }
                    det = -det;
                }

                for (int row = col + 1; row < n; row++)
                {
                    double factor = copy[row, col] / copy[col, col];
                    for (int k = col; k < n; k++)
                    {
                        copy[row, k] -= factor * copy[col, k];
                    }
                }

                det *= copy[col, col];
            }

            cachedDeterminant = det;
            hasCachedDeterminant = true;
            return cachedDeterminant;
        }
    }
}