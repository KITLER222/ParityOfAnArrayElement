using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParityOfAnArrayElement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введиет длину маассива");
            int n = int.Parse(Console.ReadLine());

            int[] array = new int[n];
            Console.WriteLine("Введиет элементы массива через пробел");
            string[] parts = Console.ReadLine().Split();


            for (int i = 0; i < n; i++)
            {
                array[i] = int.Parse(parts[i]);
            }

            for (int i = 0; i < n; i++)
            {
                string res = (array[i] % 2 == 0) ? "Четное" : "Нечетное";
                Console.WriteLine(res);
            }
        }
    }
}
