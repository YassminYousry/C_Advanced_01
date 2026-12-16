using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_01
{
    internal class Container<T>
    {
        private T? item;

        public void Add(T value)
        {
            item = value;
        }

        public T? Get()
        {
            return item;
        }

        public T? GetDefault()
        {
            return default(T);
        }

    }

    class Pair<T1, T2>
    {
        public T1 First { get; set; }
        public T2 Second { get; set; }

        public Pair(T1 first, T2 second)
        {
            First = first;
            Second = second;
        }
    }

    class Repository<T> : IRepository<T>
    {
        private T? item;

        public void Add(T item)
        {
            this.item = item;
        }

        public T? Get()
        {
            return item;
        }
    }

    class MyClassStruct<T> where T : struct
    {
        public T Value { get; set; }

        public MyClassStruct(T value)
        {
            Value = value;
        }
    }

    class MyClassClass<T> where T : class
    {
        public T Value { get; set; }

        public MyClassClass(T value)
        {
            Value = value;
        }
    }

    class Factory<T> where T : new()
    {
        public T Create()
        {
            return new T();
        }
    }
    class Student : IPrintable
    {
        public string Name { get; set; }

        public Student()
        {
            Name = "Unknown";
        }

        public void Print()
        {
            Console.WriteLine("Student Information");
        }
    }
    class Printer<T> where T : IPrintable
    {
        public void PrintItem(T item)
        {
            item.Print();
        }
    }

    class Animal
    {
        public void Eat()
        {
            Console.WriteLine("Animal is eating");
        }
    }
    class Dog : Animal
    {
    }
    class AnimalContainer<T> where T : Animal
    {
        public void Show(T animal)
        {
            animal.Eat();
        }
    }

    class MultiConstraints<T> where T : class, IPrintable, new()
    {
        public void Show()
        {
            T item = new T();
            item.Print();
        }
    }

    class SafeList<T>
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public T? Get(int index)
        {
            if (index >= 0 && index < items.Count)
            {
                return items[index];
            }

            return default(T);
        }
    }
}
