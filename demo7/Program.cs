using System;
namespace demo7
{
    struct student{
        public string sname;public double score;public int id;
        student(string sn,double sc,int i){sname=sn;score=sc;id=i;}
    }
    class Program
    {
        static void swap(ref student a,ref student b){student temp=a;a=b;b=temp;} 
        static bool cmp(student a,student b)
        {
            if (a.score==b.score) return a.id<b.id;
            return a.score<b.score;
        }
        static void Main(string[] args)
        {
            /*          
            int[] arr= new int[6]{3,4,2,5,6,2};
            Console.Write("排序之前的数组：");
            foreach(int v in arr) Console.Write("{0} ",v);Console.Write('\n');
            
            bubblesort(arr);
            Console.Write("排序之后的数组：");
            foreach(int v in arr) Console.Write("{0} ",v);Console.Write('\n'); */
/* 
            int cnt=3;
            student[] ss = new student[cnt];
            // 1.输入
            Console.WriteLine("请输入:姓名sname,分数score");
            for (int i = 0; i < cnt; i++)
            {
                string outputs=Console.ReadLine();
                string[] ans=outputs.Split(',');
                ss[i].id=i;ss[i].sname=ans[0];ss[i].score=double.Parse(ans[1]);
            } */
            string[] rawss=File.ReadAllLines("学生名单.txt");
            student[] ss = new student[rawss.Length];
            double sum=0;
            for(int i=0;i<rawss.Length;i++)
            {
                string outputs=rawss[i];
                string[] ans=outputs.Split(',');
                ss[i].id=i;ss[i].sname=ans[0];ss[i].score=double.Parse(ans[1]);        
                sum+=ss[i].score;
            }
            //2.排序
            bubblesort(ss);

            //3.控制台输出
            Console.WriteLine("输出:");
            foreach(student s in ss) Console.WriteLine("id:{0},姓名:{1},成绩:{2}",s.id,s.sname,s.score);        
            Console.WriteLine("平均分:{0}",sum/ss.Length);

            //4.将结果保存到文件中
            StreamWriter sw = new StreamWriter("排序后的名单.txt");
            sw.WriteLine("平均分:{0}",sum/ss.Length);
            foreach(student s in ss)sw.WriteLine("id:{0},姓名:{1},成绩:{2}",s.id,s.sname,s.score);
            sw.Close();
        }
        static void bubblesort(student[] arr)
        {
            int n=arr.Length;
            for (int i = 0; i < n - 1; i++)
                for (int j = 0; j < n - 1 - i; j++)   
                    if (cmp(arr[j],arr[j+1])) //降序        
                        swap(ref arr[j],ref arr[j+1]);     
        }
    }
}