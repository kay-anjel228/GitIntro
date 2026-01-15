using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GitIntro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Как вас зовут?");
            string name = Console.ReadLine();
            Console.WriteLine("Приятно познакомиться!");
            Console.WriteLine($"Привет, {name}!");
            Console.WriteLine($"Время: {DateTime.Now}");
        }
    }
}
