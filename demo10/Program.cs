using System;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Serialization;
namespace hello
{
    struct student_info{
        public string sname;public int age;public double score;
        public student_info(string s,int a,double sc=0){sname=s;age=a;score=sc;}  //结构体的构造函数
    }
    class cls25
    {
        public int length
        {
            get {return ncount;}
            set {if (value>=0) ncount=value; else ncount=0;}
        }
        private int ncount;
        public student_info[] info_students;
        public string strclassname="NULL";
        public string strclassgrade="NULL";
        public cls25(string spath,string cname,string cgrade) //类的构造函数
        {
            strclassname=cname;
            strclassgrade=cgrade;
            string[] anstemp= File.ReadAllLines(spath);
            ncount=anstemp.Length;  //总行数->学生数
            info_students = new student_info[ncount]; 
            for (int i = 0; i < ncount; i++)
            {
                string ans=anstemp[i];
                string[] ans_para=ans.Split(',');
                info_students[i] = new student_info(ans_para[0],int.Parse(ans_para[1]),Double.Parse(ans_para[2]));
            }
        }
        public void Print(){
            for (int i = 0; i < ncount; i++)
                Console.WriteLine("学生:{0},年龄:{1},成绩:{2}",info_students[i].sname,info_students[i].age,info_students[i].score);
        }
        public double avgscore()
        {
            double sum=0;
            foreach(student_info sinfo in info_students) sum+=sinfo.score;
            return (double)sum/ncount;
        }
        public void Getrank(int rk=1)
        {
            //sort
            for (int i = 0; i < ncount - 1; i++)
                for (int j = 0; j < ncount - 1 - i; j++)
                    if (info_students[j].score < info_students[j + 1].score)
                    {
                        //swap
                        student_info temp=info_students[j];
                        info_students[j]=info_students[j+1];
                        info_students[j+1]=temp;
                    }
            Console.WriteLine("成绩第 {0} 名为学生{1},年龄:{2},成绩:{3}",rk,info_students[rk-1].sname,info_students[rk-1].age,info_students[rk-1].score);    
        }
        public void Getinfo(){Console.WriteLine("该班信息 班名:{0},学生人数:{1},班级分数:{2}",strclassname,ncount,strclassgrade);}
    }
    class Program
    {
        static void Main(string[] args)
        {
            cls25 c = new cls25("1.txt","25工业设计实验班","85");
            Console.WriteLine("当前学生的名单：");
            Console.WriteLine("————————————————");
            c.Print();      //打印学生名单
            Console.WriteLine("————————————————");
            c.Getinfo();    //打印班级情况
            double avgs=c.avgscore();
            Console.WriteLine("全班同学的平均值是:{0:F2}",avgs);
            c.Getrank(2);   //打印成绩第几名同学的学生情况
        }
    }
}