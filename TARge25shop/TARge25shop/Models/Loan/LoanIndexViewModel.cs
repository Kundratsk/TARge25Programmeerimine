namespace TARge25shop.Models.Loan
{
    public class LoanIndexViewModel
    {
        public Guid Id { get; set; }
        public string BookTitle { get; set; }
        public string ReaderName { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}