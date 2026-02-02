using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dog dog = new Dog();
            dog.eat(); 
            dog.bark();
            Horse horse = new Horse();
            horse.eat();
            horse.Run();    
            horse.neigh();
            Eagle eagle = new Eagle();
            eagle.eat();
            eagle.fly();
            eagle.hunt();
            penguin penguin = new penguin();
            penguin.eat();
            penguin.fly();
            penguin.swim();

            // Salary Calculation
            Salary salary = new Salary();
            salary.showSalary();
            Console.ReadLine();
        }
    }
}
