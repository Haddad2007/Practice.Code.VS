//تمرین 3
using System;

namespace P3
{
    public class Program
    {
        static void Main()
        {
            Console.WriteLine("Adad Zoj ra Vared Konid: ");
            int n=Convert.ToInt32(Console.ReadLine());

            IsEven(n);
            if (IsEven(n))
            {
                bool Found = false;
     
                for(int p=2;p<=n/2;p++)
                { int q = n - p;
                    if (IsPrime(q) && IsPrime(p))
                    {
                        Console.WriteLine($"{q}+{p}={n}");                     
                    }
                }               
            }
            else
            {
                Console.WriteLine($"sorry ({n}) is not Zoj");
                bool Found = true;
            }
        }
        static bool IsEven(int n)
        {
            if (n == 2)
            {
                Console.WriteLine("adad (2) Zoj & Aal ast leza dar inja ghabel ghaboul nixt.");
            }
            return n % 2 == 0;
        }

        static bool IsPrime(int a)
        {
            if (a < 2)
            { return false; }

            for(int i = 2; i <=Math.Sqrt(a);i++)
            {
                if (a % i == 0)
                {
                    return false;
                }
                
            }
            return true;
        }
    }
}
