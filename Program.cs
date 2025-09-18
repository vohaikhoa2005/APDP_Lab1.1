namespace Lab1._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Book example
            //var book = new Book("C# in Depth", 49.99m, 10, "Jon Skeet");
            //book.SellCopy();
            //book.OrderCopies(5);

            Book book = new Book("C# in Depth", 49.99m, 10, "Jon Skeet");

            Console.WriteLine(book.ToString());

            // Magazine example
            //var magazine = new Magazine("Tech Monthly", 5.99m, 20, 10, 42);
            //magazine.SellCopy();
            //magazine.AdjustQty(15);
            //magazine.RecNewIssue(43);

            Magazine magazine = new Magazine("Tech Monthly", 5.99m, 20, 10, 42);
          
            Console.WriteLine(magazine.ToString());

        }
    }
}
