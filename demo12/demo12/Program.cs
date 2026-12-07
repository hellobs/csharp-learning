using System;
using System.Net.NetworkInformation;
namespace hello
{
    class Animal
    {
        public string sname;
        public int age;
        public Animal(string sn,int ag)
        {
            sname=sn;age=ag;
        }
        public virtual void Sound(){Console.WriteLine("叫");}
        public void showinfo()
        {
            Console.WriteLine("Sname:{0},Age:{1}",sname,age);
        }
    }
    class Dog : Animal
    {
        public override void Sound(){Console.WriteLine("旺旺");}
        public void hunt(){Console.WriteLine("我会打猎");}
        public double speed;
        public Dog(string sn,int ag,double spd) : base(sn, ag){speed=spd;}
    }
    class Cat : Animal
    {
        public override void Sound(){Console.WriteLine("喵喵喵");}
        public void idle() {Console.WriteLine("idle.");}
        public Cat(string sn,int ag):base(sn,ag){}
    }
    static class Mymath{  //静态类的定义
        public static double pi=3.14;
        public static int Max(int a,int b)
        {
            if (a>b) return a;else return b;
        }
        public static double Max(double a,double b)
        {
            return (a>b)?a:b;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Animal ani = new Animal("a",15);
            ani.Sound();
            Dog d = new Dog("b",16,15f);
            d.Sound();
            Cat c = new Cat("c",15);
            c.Sound();
            Console.WriteLine("调用静态类Mymath");
            Console.WriteLine(Mymath.Max(12,23).ToString());
            Console.WriteLine(Mymath.Max(24.5f,10.3f).ToString());
        }
    }
}