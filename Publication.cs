namespace Lab1._1
{
    public class Publication
    {
        public string Title { get; set; }
        public decimal Price { get; set; }
        public int Copies { get; set; }

        public Publication(string title, decimal price, int copies)
        {
            Title = title;
            Price = price;
            Copies = copies;
        }

        public virtual void SellCopy()
        {
            if (Copies > 0)
            {
                Copies--;
                Console.WriteLine($"Sold one copy of '{Title}'. Remaining copies: {Copies}");
            }
            else
            {
                Console.WriteLine($"No copies left of '{Title}' to sell.");
            }
        }

        public override string ToString()
        {
            return Title;
        }
    }
}