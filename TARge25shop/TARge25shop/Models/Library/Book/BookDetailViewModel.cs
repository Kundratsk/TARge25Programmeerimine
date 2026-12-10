using TARge25shop.Core.Domain;
using LoanEntity = TARge25shop.Core.Domain.Loan;

namespace TARge25shop.Models.Library.Book
{
    public class BookDetailViewModel
    {

        public Guid? Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public ICollection<LoanEntity> Loans { get; set; }
            = new List<LoanEntity>();
        public bool IsAvailable { get; set; }
        public int? PublishedYear { get; set; }

    }
}
