using System;
using System.Runtime.Intrinsics.X86;
namespace Hello
{

    class Program
    {
/*      static string[] names = new string[5];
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
            int[,] table= new int[3,2]{{1,2},{3,4},{5,6}};
            Console.WriteLine(table.GetLength(0));
            Console.WriteLine(table.Length/table.GetLength(0));

            int[][] arrScore=new int[3][]{new int[2]{1,2},new int[3]{1,2,3},new int[4]{6,7,8,9}};
            for (int i = 0; i < arrScore.Length; i++)
            {
                for (int j = 0; j < arrScore[i].Length; j++)
                {
                    Console.Write("{0},",arrScore[i][j]);
                }
                Console.Write("\n");
            }
        }  */
        struct student_info
        {
            public string sname;
            public string sno;
            public int age;
            public double score;
        }
        static void Main(string[] args)
        {
            int N=3;
            //1.获取信息
            student_info[] ss = new student_info[N];

            for (int i = 0; i < N; i++)
            {
                Console.Write("请输入信息(姓名sname,学号sno,年龄age,分数score):");
                string inputs=Console.ReadLine();
                string[] ans=inputs.Split(',');
                ss[i].sname=ans[0];
                ss[i].sno=ans[1];
                ss[i].age=int.Parse(ans[2]);
                ss[i].score=double.Parse(ans[3]);
            }
            //2.输出平均分avgscore
            double sum=0f;
            foreach(student_info s in ss)
            {
                sum+=s.score;
            }
            Console.WriteLine(sum/ss.Length);
        }
    }
}
