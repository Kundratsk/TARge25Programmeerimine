using TARge25shop.Core.Domain;

namespace TARge25shop.Models.Library.Book
{
    public class BookDetailViewModel
    {

        public Guid? Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public ICollection<Loan> Loans { get; set; }
            = new List<Loan>();
        public bool IsAvailable { get; set; }
        public int? PublishedYear { get; set; }

    }
}
