using System.Drawing;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GNET_C_BASICS04
{
    #region Question 1 
    //Add a private string password = "secret"; field to a Book class. Try to print it from Main
    //(outside the class). What happens, and why?
    public class Book
    {
        private string password;
        internal int copiesInStock = 5;

    }

    #endregion

    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question 1 
            // Add a private string password = "secret"; field to a Book class. Try to print it from Main
            //(outside the class). What happens, and why?
            //Book book = new Book();
            //book.password;
            // Error CS0122: 'Book.password' is inaccessible due to its protection level
            #endregion

            #region QUESTION 2
            //  Add an internal int copiesInStock = 5; field to Book.Print it from Main.Does it compile?
            //Why?
            Book book = new Book();
            Console.WriteLine(book.copiesInStock);

            #endregion

        }
}
}
