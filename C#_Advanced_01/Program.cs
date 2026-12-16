namespace C__Advanced_01
{
    internal class Program
    {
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

            Pair<int, string> student = new Pair<int, string>(1, "Yassmin");

            Console.WriteLine(student.First);
            Console.WriteLine(student.Second);
            #endregion

            #region Q04
            #endregion

            #region Q05
            #endregion
            #region Q06
            #endregion

            #region Q07
            #endregion

            #region Q08
            #endregion

            #region Q09
            #endregion

            #region Q10
            #endregion

            #region Q11
            #endregion

            #region Q12
            #endregion

            #region Q13
            #endregion

            #region Q14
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
