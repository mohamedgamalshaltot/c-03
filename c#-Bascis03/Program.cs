using System.Drawing;
using System.Runtime.Intrinsics.X86;

namespace c__Bascis03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
          
          
            #region Question 9
            //Given int pages = 464;, convert it into a string using ToString() and print its type using GetType() to prove it's now a string.
            
                int pages2 = 464;
                string pagesAsString = pages2.ToString();
                Console.WriteLine(pagesAsString);
                Console.WriteLine(pagesAsString.GetType());

            #endregion
            
           
           
        }
    }
}
           
