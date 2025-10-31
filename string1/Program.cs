/*using System;

namespace MyString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = "Sachin Tendulkar";
            int length = name.Length;
            Console.WriteLine("Length of the given string is " + length);
            string a = "Mashup Stack";
            //First character
            Console.WriteLine("First character is " + a[0]);
            //Second character
            Console.WriteLine("Second character is " + a[1]);
            //Last character
            Console.WriteLine("Last character is " + a[a.Length - 1]);
            Console.WriteLine(a.IndexOf('s'));
            Console.WriteLine(a.LastIndexOf('a'));
            string b = "Hello World";
            Console.WriteLine(b.Substring(6));
            Console.WriteLine(b.Substring(6, 3));
            Console.WriteLine(b.ToUpper());
            Console.WriteLine(b.ToLower());
            Console.WriteLine(b.Replace("o", "a"));
            string c = "     Hello World     ";
            Console.WriteLine(c.Trim());

            int d= 50;
            string e = Convert.ToString(d);
            Console.WriteLine(d.GetType());
            Console.WriteLine(e.GetType());

        }
    }
}*/
using System;

namespace MyString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string a = "Hello World";
            string[] words = a.Split(' ');
            string joinedString = string.Join(',', words);
            Console.WriteLine(joinedString);
        }
    }
}
