using System;
using System.Threading.Tasks;

class Program
{
    static bool IsPrime(int n)
    {
        if (n < 2) return false;

        for (int i = 2; i <= Math.Sqrt(n); i++)
        {
            if (n % i == 0)
                return false;
        }

        return true;
    }

    static void Main()
    {
        Task task = Task.Run(() =>
        {
            for (int i = 0; i <= 1000; i++)
            {
                if (IsPrime(i))
                    Console.Write(i + " ");
            }
        });

        task.Wait();
    }
}