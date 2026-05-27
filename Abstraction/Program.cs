using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction
{
  
    abstract class AbstractClass
    {
      
        public void Start()
        {
            Console.WriteLine("Started the Class");
        }

        public void Resume()
        {
            Console.WriteLine("Resumed the Class");
        }
        public void Display()
        {
            Console.WriteLine("Welcome");
        }

   
        public abstract void End();
    }

   
    class DerivedClass : AbstractClass
    {
        public override void End()
        {
            Console.WriteLine("Session Has Ended");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
          
            AbstractClass obj = new DerivedClass();
            obj.Display();
            obj.Start();
            obj.Resume();
            obj.End();
            Console.ReadLine();
        }
    }
}