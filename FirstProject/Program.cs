using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstProject
{
    internal class Program
    {
        static void Main(string[] args)
        {


            string name;
            string lastname;
            Console.WriteLine("Введите имя:");
            name = Console.ReadLine();
            Console.WriteLine("Введите фамилия:");
            lastname = Console.ReadLine();
            
            Console.WriteLine("Hello {0} {1}", name, lastname);



            Console.ReadLine();
        }
    }
}
