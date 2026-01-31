using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Program
    {
        static void Main(string[] args)
        {
            // проверочка, понимание как оно работает

            //Process process = new Process();
            //process.StartInfo.FileName = "ConsoleApp2.exe";

            //process.Start();

            //Console.WriteLine("Процесс запущен");
            //Console.WriteLine($"ID: {process.Id}");
            //Console.WriteLine($"Имя: {process.ProcessName}");
            //Console.WriteLine($"Время запуска: {process.StartTime}");

            //Thread.Sleep(10000); // 10 секунд

            //if (!process.HasExited)
            //{
            //    process.Kill();
            //    Console.WriteLine("Процесс остановлен");
            //}

            //задание 1

            //string baseDir = "Docs";
            //string contractsDir = Path.Combine(baseDir, "Contracts");
            //string reportsDir = Path.Combine(baseDir, "Reports");

            //Directory.CreateDirectory(contractsDir);
            //Directory.CreateDirectory(reportsDir);

            //foreach (string file in Directory.GetFiles(baseDir))
            //{
            //    if (file.EndsWith(".pdf"))
            //    {
            //        File.Move(file, Path.Combine(contractsDir, Path.GetFileName(file)));
            //    }
            //    else if (file.EndsWith(".docx"))
            //    {
            //        File.Move(file, Path.Combine(reportsDir, Path.GetFileName(file)));
            //    }
            //}

            //Console.WriteLine("Файлы распределены");




            //задание 2 не знаю как сделать


            //задание 3

            Process p = new Process();
            p.StartInfo.FileName = "notepad";
            p.StartInfo.Arguments = "/r /d %DATE% ";
            p.StartInfo.UseShellExecute = true;

            p.Start();
            if (p.WaitForExit(5000))
            {
                Console.WriteLine($"Процесс завершился сам");
            }
            else
            {
                p.Kill();
                Console.WriteLine($"Процесс был завершен принудительно");
            }
        }
    }
}
