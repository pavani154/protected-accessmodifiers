using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace protected_accessmodifiers
{
    //class myclass
    //{
    //    protected int a = 10;
        
    //    public void method()
    //    {
    //        Console.WriteLine("value of a is:" + a);
    //    }
    //}
    //class newclass: myclass
    //{
    //    public void display()
    //    {
    //        Console.WriteLine("value of a is:" + a);
    //    }
    //}
    class student
    {
        protected string name;
        protected int age;
        protected student(int id,string name,int age)
        {
            Console.WriteLine("constructor is called:" + id);
            Console.WriteLine("constructor is called:" + name);
            Console.WriteLine("constructor is called:" + age);
        }
    }
    class collegestudent:student
    {
        public collegestudent(int id,string name,int age) :base(id,name,age)
        {
            Console.WriteLine("college student called:"+id);
            Console.WriteLine("college student called:" + name);
            Console.WriteLine("college student called:" + age);

        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //newclass obj=new newclass();
            //obj.display();
            //obj.method();
            collegestudent stu = new collegestudent(101,"ram",21);
        }
    }
}
