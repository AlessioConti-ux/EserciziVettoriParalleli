namespace EserciziVettoriParalleli
{
    internal class Program
    {

            static void popolaVendite(int[] A, int[] B)
            {

                Random rng = new Random();

                for (int i = 0; i < A.Length; i++)
                {
                    A[i] = rng.Next(100, 1001);

                }

                for (int i = 0; i < B.Length; i++)
                {
                    B[i] = 0;
                }


            }


            static void Main(string[] args)
            {
                int[] A = new int[12];
                int[] B = new int[12];

                popolaVendite(A, B);

                Console.WriteLine(A + " ");
                Console.WriteLine(" ");
                Console.WriteLine(B + " ");

        }
        }
    }


