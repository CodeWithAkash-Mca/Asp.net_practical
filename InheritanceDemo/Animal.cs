using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceDemo
{
    public class Animal
    {
        public void eat()
        {
            Console.WriteLine("The animal is eating.");
        }
    }
    
    public class Dog : Animal
    {
        public void bark()
        {
            Console.WriteLine("The dog is barking.");
        }
    }
    
    public class Mammal : Animal
    {
        public void Run()
        {
            Console.WriteLine("The mammal is running.");
        }
    }

    public class Horse : Mammal
    {
        public void neigh()
        {
            Console.WriteLine("The horse is neighing.");
        }
    }

    public class Bird : Animal
    {
        public void fly()
        {
            Console.WriteLine("The bird is flying.");
        }
    }

    public class Eagle : Bird
    {
        public void hunt()
        {
            Console.WriteLine("The Eagle is hunting.");
        }
    }

    public class penguin : Bird
    {
        public void swim()
        {
            Console.WriteLine("The penguin is swimming.");
        }
    }

}
