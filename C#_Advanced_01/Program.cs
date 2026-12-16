namespace C__Advanced_01
{
    internal class Program
    {
        static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

        static T FindMax<T>(T a, T b) where T : IComparable<T>
        {
            return a.CompareTo(b) > 0 ? a : b;
        }

        static void Main(string[] args)
        {
            #region Q01
            /*
             A generic class is a class that uses a type parameter (T) instead of a specific data type. This allows the same class to work with different types of data.

            Use:
            1- Code Reusability
            - Write one class that works with many data types.
            - No need to create separate classes for int, string, etc.

            2- Type Safety
            - Errors are caught at compile time.
            - Prevents storing the wrong type of data.

            3- Better Performance
            - Avoids boxing and unboxing for value types.
             */
            #endregion

            #region Q02
            //Container<int> number = new Container<int>();
            //number.Add(100);
            //Console.WriteLine(number.Get());

            //Container<string> text = new Container<string>();
            //text.Add("Hello");
            //Console.WriteLine(text.Get());
            #endregion

            #region Q03
            // Multiple type parameters allow a generic class to work with more than one data type at the same time.
            // This is useful when you need to store or manipulate two different types of values in the same class.

            //Pair<int, string> student = new Pair<int, string>(1, "Yassmin");

            //Console.WriteLine(student.First);
            //Console.WriteLine(student.Second);
            #endregion

            #region Q04
            // A generic method is a method that uses a type parameter (T) instead of a specific data type. It can work with different types without rewriting the method
            // uses:
            // - Code Reusability for different data types
            // - Type Safety
            // - Reduce duplicate code

            //int x = 10, y = 20;
            //Swap(ref x, ref y);

            //Console.WriteLine($"x = {x}, y = {y}");

            //string s1 = "Hello";
            //string s2 = "World";

            //Swap(ref s1, ref s2);

            //Console.WriteLine($"s1 = {s1}, s2 = {s2}");
            #endregion

            #region Q05
            //int maxInt = FindMax(10, 20);
            //Console.WriteLine(maxInt);

            //string maxString = FindMax("Apple", "Banana");
            //Console.WriteLine(maxString);
            #endregion

            #region Q06
            // A generic interface is an interface that uses a type parameter (T). It allows the same interface to work with different data types while maintaining type safety

            //Repository<string> text = new Repository<string>();
            //text.Add("Hello");
            //Console.WriteLine(text.Get());

            //Repository<int> numbers = new Repository<int>();
            //numbers.Add(4);
            //Console.WriteLine(numbers.Get());
            #endregion

            #region Q07
            /*
             The struct constraint is used in generics to restrict the type parameter to value types (structures) only
             This means the generic type can be:
              - int
              - double
              - char
              - bool
              - Any user-defined struct
             
             But it cannot be:
             - string
             - class objects
             - Any reference type
             */

            // MyClassStruct<string> text = new MyClassStruct<string>("Hello"); // Error: string is a reference type, not a value type

            //MyClassStruct<int> num = new MyClassStruct<int>(100);
            //Console.WriteLine(num.Value);
            #endregion

            #region Q08
            /*
             The class constraint is used in generics to restrict the type parameter to reference types only
             This means T can be:
             - string
             - Any class you create
             - Other reference types

             But it cannot be:
             - int
             - double
             - bool
             - Any struct
            */

            //MyClass<int> number = new MyClass<int>(10); // Error: int is a value type, not a reference type

            //MyClassClass<string> text = new MyClassClass<string>("Hello");
            //Console.WriteLine(text.Value);
            #endregion

            #region Q09
            // The new() constraint is used in generics to ensure that the type parameter has a public parameterless constructor

            //Factory<Student> factory = new Factory<Student>();
            //Student student = factory.Create();
            //Console.WriteLine(student.Name);
            #endregion

            #region Q10
            //The interface constraint is used in generics to ensure that a type parameter(T) implements a specific interface

            //Student student = new Student();
            //Printer<Student> printer = new Printer<Student>();
            //printer.PrintItem(student);
            #endregion

            #region Q11
            // The base class constraint is used in generics to ensure that a type parameter (T) is a specific base class or a class that inherits from it

            //AnimalContainer<Dog> container = new AnimalContainer<Dog>();
            //Dog dog = new Dog();
            //container.Show(dog);
            #endregion

            #region Q12
            /*
             When combining constraints, their order matters:
             - class must come first
             - Interface constraints come next
             - new() must come last
             */

            //MultiConstraints<Student> container = new MultiConstraints<Student>();
            //container.Show();
            #endregion

            #region Q13
            // The default keyword is used to get the default value of a type (T) without knowing its actual data type

            //Container<int> num = new Container<int>();
            //Console.WriteLine(num.GetDefault());

            //Container<bool> flag = new Container<bool>();
            //Console.WriteLine(flag.GetDefault());

            //Container<string> text = new Container<string>();
            //Console.WriteLine(text.GetDefault() == null);
            #endregion

            #region Q14
            //SafeList<int> numbers = new SafeList<int>();

            //numbers.Add(10);
            //numbers.Add(20);
            //numbers.Add(30);

            //Console.WriteLine(numbers.Get(0));
            //Console.WriteLine(numbers.Get(2));
            //Console.WriteLine(numbers.Get(5));
            #endregion

            #region Q15
            #endregion

            #region Q16
            #endregion

            #region Q17
            #endregion

            #region Q18
            #endregion

            #region Q19
            #endregion

            #region Q20
            #endregion

        }
    }
}
