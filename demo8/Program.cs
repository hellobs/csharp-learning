using System;
using System.Diagnostics;
namespace hello
{
    class Program
    {
        static void Main(string[] args)
        {
            StreamReader sr = new StreamReader("1.txt");
            string s = sr.ReadLine();
            int length=0;
            while (s != null)
            {
                Console.WriteLine(s);
                length++;
                s=Console.ReadLine();
            }
            Console.WriteLine(length);
            //File.READALLLINE

            StreamWriter sw = new StreamWriter("");
            sw.WriteLine("pig");

        }
    }
}