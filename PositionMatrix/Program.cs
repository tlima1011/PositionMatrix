using System;
namespace PositionMatrix
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] vect = Console.ReadLine().Split(' ');
            int m = int.Parse(vect[0]);
            int n = int.Parse(vect[1]);

            int[,] mat = new int[m, n]; 
            
            for(int i = 0; i < m; i++)
            {
                string[] x = Console.ReadLine().Split(' ');
                for(int j = 0; j < n; j++)
                {
                    mat[i,j] = int.Parse(x[j]);
                }
            }



        }
    }
}
