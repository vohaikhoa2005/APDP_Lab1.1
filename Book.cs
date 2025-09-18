namespace Lab1._1
{
    public class Book : Publication
    {
        public string Author { get; set; }

        public Book(string title, decimal price, int copies, string author)
            : base(title, price, copies)
        {
            Author = author;
        }

        public void OrderCopies(int quantity)
        {
            Copies += quantity;
            Console.WriteLine($"Ordered {quantity} copies of '{Title}' by {Author}. Total copies: {Copies}");
        }

        public override String ToString()
        {
            return base.ToString() + " by " + Author;
        }
    }
}