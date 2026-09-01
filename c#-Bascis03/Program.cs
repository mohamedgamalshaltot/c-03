using System.Drawing;
using System.Runtime.Intrinsics.X86;

namespace c__Bascis03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
          
            #region Question 8
            //Given string yearText = "2023";, convert it using int.Parse(). Then given string badText = "abc";, use int.TryParse() to safely try converting it, and print "Invalid number" if it fails.
            string yearText = "2023";
            int year = int.Parse(yearText);
            Console.WriteLine(year);

            string badText = "abc";
            bool isValid = int.TryParse(badText, out int badNumber);
            if (!isValid)
            {
                Console.WriteLine("Invalid number");
            }
            #endregion
           
           
        }
    }
}
           
