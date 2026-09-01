using System.Drawing;
using System.Runtime.Intrinsics.X86;

namespace c__Bascis03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            #region Question 6
            //Declare a double price = 49.99; then convert it into an int using a cast.
            double price = 49.99;
            int priceInt = (int)price;
            Console.WriteLine(priceInt);

            #endregion

            #region Question 7
            //Given string pagesText = "464";, convert it into an int using the Convert class.

            string pagesText = "464";
            int pages = Convert.ToInt32(pagesText);
            Console.WriteLine(pages);

            #endregion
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
            #region Question 9
            //Given int pages = 464;, convert it into a string using ToString() and print its type using GetType() to prove it's now a string.
            
                int pages2 = 464;
                string pagesAsString = pages2.ToString();
                Console.WriteLine(pagesAsString);
                Console.WriteLine(pagesAsString.GetType());

            #endregion
            #region Question 10
            //Declare int copies = 100;. Box it into an object variable, then unbox it back into a new int variable, and print both.

            int copies = 100;
            object obj = copies;
            int unboxedCopies = (int)obj;
            Console.WriteLine(copies);
            Console.WriteLine(unboxedCopies);
            #endregion
            #region Question 11
            
                //Given int pages = 464;, write an if / else statement that prints "Long Book" if pages is greater than 300, otherwise prints "Short Book".
                int Pages = 464;
                if (Pages > 300)
                {
                    Console.WriteLine("Long Book");
                }
                else
                {
                    Console.WriteLine("Short Book");
                }

            #endregion
            #region Question 12
            // Given int pages = 464; and bool isAvailable = true;, print "You can borrow this book" only if pages is greater than 300 and isAvailable is true.Use the && operator.

            {
                int Pages02 = 464;
                bool isAvailable = true;
                if (Pages02 > 300 && isAvailable)
                {
                    Console.WriteLine("You can borrow this book");
                }
            }
            #endregion
           
           
            
        }
    }
}
