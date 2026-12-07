using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using System.IO;
namespace hello
{
    struct student_info
    {
        public string sname;
        public string sex;
        public string hobby;
        public int age;
        
        public double score;
        public student_info(string sn,string se,int ag,string ho,double sc) {sname=sn;sex=se;age=ag;hobby=ho;score=sc;}
        public student_info(string s)
        {
            string[] tmp=s.Split(",");
            sname=tmp[0];sex=tmp[1];age=int.Parse(tmp[2]);hobby=tmp[3];score=double.Parse(tmp[4]);
        }
    }
    class School
    {
        public student_info[] info_students;
        public int ncount;
        public string schoolname;

        public School(string path,string sn="null")
        {
            schoolname=sn;
            string[] filetemp = File.ReadAllLines(path);
            ncount=filetemp.Length;
            info_students = new student_info[ncount];
            for (int i = 0; i < ncount; i++) 
            {
                string line=filetemp[i];
                //string[] infos=line.Split();
                //info_students[i] = new student_info(infos[0],infos[1],int.Parse(infos[2]),infos[3],double.Parse(infos[4]));
                info_students[i] = new student_info(line);
            }   
        }
        public int getlength() {return ncount;}
        public void addstudent(string other)
        {
            string[] infos=other.Split(',');
            student_info[] temp_info = new student_info[++ncount];
            Array.Copy(info_students,0,temp_info,0,ncount-1);
            temp_info[ncount-1] = new student_info(infos[0],infos[1],int.Parse(infos[2]),infos[3],double.Parse(infos[4]));
            info_students=temp_info;
        }
        public void addstudent(student_info[] others)  //尾插
        {
            student_info[] tmp = new student_info[ncount+others.Length];
            Array.Copy(info_students,0,tmp,0,ncount);
            Array.Copy(others,0,tmp,ncount,others.Length); //copy:新->旧
            ncount+=others.Length;
            info_students=tmp;
        }
        public void Print()
        {
            Console.WriteLine("班级现状:");
            for (int i = 0; i < ncount; i++)
            {
                Console.WriteLine("姓名:{0},性别:{1},年龄:{2},爱好:{3},成绩:{4}",info_students[i].sname,
                info_students[i].sex,info_students[i].age,info_students[i].hobby,info_students[i].score
            );
            }

        }

    }
    class Program
    {

        static void Main(string[] args)
        {
            School sc = new School("1.txt");
            //初始状态
            sc.Print();
            Console.WriteLine("当前学生人数:{0}",sc.getlength());

            //增加一个学生
            Console.WriteLine("-----------------");
            Console.WriteLine("增加一个学生");
            string tmp1="D,女,23,网球,67";
            sc.addstudent(tmp1);
            sc.Print();
            Console.WriteLine("当前学生人数:{0}",sc.getlength());

            //增加多个学生
            Console.WriteLine("-----------------");
            Console.WriteLine("增加多个学生");
            student_info[] s_infos = new student_info[2];
            s_infos[0] = new student_info("E,男,23,篮球,89");
            s_infos[1] = new student_info("F,女,24,乒乓球,90");
            sc.addstudent(s_infos);
            sc.Print();
            Console.WriteLine("当前学生人数:{0}",sc.getlength());
        }
    }
}