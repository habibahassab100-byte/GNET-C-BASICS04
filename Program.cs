using System.Drawing;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GNET_C_BASICS04
{

   public enum Genre { Fiction, NonFiction, Science }
    #region Question 1 
    //Add a private string password = "secret"; field to a Book class. Try to print it from Main
    //(outside the class). What happens, and why?

    public class Book
    {
        private string password = "secret";
        #endregion
        internal int copiesInStock = 5;
        public string Title;
        public Genre Genre { get; set; }


    }

    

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
            //Book book = new Book();
            //Console.WriteLine(book.copiesInStock);

            #endregion
            #region Question 3
            // Add a public string Title; field to Book.Set it and print it from Main.

            // Book book = new Book();
            // book.Title = "Oliver Twist";
            // Console.WriteLine(book.Title);
            #endregion
            #region Question 4 
            // Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
            //assign it Genre.Science, and print it.
            //Book book = new Book();
            //book.Genre = Genre.Science;
            //Console.WriteLine(book.Genre);
            #endregion
            #region Question 5
            //Using the Genre enum above, print the underlying int value of
            //Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.

            //Console.WriteLine((int)Genre.Fiction);     
            //Console.WriteLine((int)Genre.NonFiction);   
            //Console.WriteLine((int)Genre.Science);

            #endregion
            #region Question 6
            //Given int genreNumber = 1;, cast it into a Genre value and print the result.
            //int genreNumber = 1;
            //Console.WriteLine((Genre)genreNumber);
            #endregion
            #region Question 7 
            //Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.
            //Genre genre = Genre.Fiction;
            //Console.WriteLine(genre.ToString());    
            #endregion
            #region Question 8
            //Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and
            //print the result
            // string genreText = "Science";
            // Console.WriteLine(Enum.Parse(typeof(Genre), genreText));

            #endregion
            #region Question 9 
            //Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to
            //attempt the conversion. Print "Unknown genre" if it fails.
            string genreText = "Mystery";

            if (Enum.TryParse(genreText, out Genre genre))
                Console.WriteLine(genre);
            else
                Console.WriteLine("Unknown genre");
            #endregion
        }
    }
}
