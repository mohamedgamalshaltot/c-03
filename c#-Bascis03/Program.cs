using System.Drawing;
using System.Runtime.Intrinsics.X86;

namespace c__Bascis03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
          
          
         
            #region Question 10
            //Declare int copies = 100;. Box it into an object variable, then unbox it back into a new int variable, and print both.

            int copies = 100;
            object obj = copies;
            int unboxedCopies = (int)obj;
            Console.WriteLine(copies);
            Console.WriteLine(unboxedCopies);
            #endregion
           
            
           
           
        }
    }
}
           
