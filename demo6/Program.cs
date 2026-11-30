using System;
using System.Runtime.Intrinsics.X86;
namespace Hello
{
    class Program
    {
        static string[] names = new string[5];
        static string[] gender = new string[5];
        static int[] age = new int[5];
        static string[] hobby = new string[5]; 
        static long sum=0;       
        static void Main(string[] args){
            for (int i = 0; i < 5; i++)
            {
                string inputs=Console.ReadLine();
                string[] ans=inputs.Split(',');
                names[i]=ans[0];
                gender[i]=ans[1];
                age[i]=int.Parse(ans[2]);
                sum+=age[i];
                hobby[i]=ans[3];
            }
            Console.WriteLine(sum/5);
        }
    }
}
