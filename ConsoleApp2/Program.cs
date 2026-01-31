using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class Program
    {
        static void Main(string[] args)
        {
            int i = 0;

            while (true)
            {
                Console.WriteLine($"Дочерний процесс работает или нет: {i}");
                i++;
                Thread.Sleep(1000); // 1 секунда
            }
        }
    }
}
