namespace Lab1._1
{
    public class Magazine : Publication
    {
        public int OrderQty { get; set; }
        public int CurrIssue { get; set; }

        public Magazine(string title, decimal price, int copies, int orderQty, int currIssue)
            : base(title, price, copies)
        {
            OrderQty = orderQty;
            CurrIssue = currIssue;
        }

        public void AdjustQty(int newQty)
        {
            OrderQty = newQty;
            Console.WriteLine($"Adjusted order quantity for '{Title}' to {OrderQty}.");
        }

        public void RecNewIssue(int newIssue)
        {
            CurrIssue = newIssue;
            Console.WriteLine($"Received new issue #{CurrIssue} of '{Title}'. Total copies: {Copies}");
        }

        public override string ToString()
        {
            return base.ToString() + " (" + CurrIssue + ")";
        }
    }
}