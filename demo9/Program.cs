using System;
using System.Threading;
namespace hello
{
    class Program
    {
        static void Main(string[] args)
        {
            //DateTime
            DateTime dt = new DateTime(2006,12,09,3,33,3);
            DateTime dnow=DateTime.Now;
            DateTime dt100=dt.AddYears(100);
            TimeSpan ts=dt100-dnow;
            Console.WriteLine(ts.Days.ToString());

            //Thread
            string poem="床前明月光";
            foreach(char c in poem)
            {
                Console.Write(c);
                Thread.Sleep(500);
            }
            Console.WriteLine();
            
            //Random
            Random rad=new Random();
            Console.WriteLine(rad.Next(95,100));
            double[] arr = new double[10];
            for (int i = 0; i < 10; i++) {
                arr[i]=rad.Next(1,10);   
                arr[i]+= (double)rad.Next(0,100)/100.0;
            }
            //打印    
            foreach(double i in arr)Console.Write("{0} ",i);
        }
    }
}