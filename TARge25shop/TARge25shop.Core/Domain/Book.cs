namespace TARge25shop.Core.Domain;

public class Book
{

    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public ICollection<Loan> Loans { get; set; }
        = new List<Loan>();
    public bool IsAvailable { get; set; } = true;
    public int? PublishedYear { get; set; }

}
