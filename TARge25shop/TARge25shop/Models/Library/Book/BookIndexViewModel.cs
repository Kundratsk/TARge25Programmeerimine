using TARge25shop.Core.Domain;

namespace TARge25shop.Models.Library.Book
{
    public class BookIndexViewModel
    {
        public Guid? Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
        public int? PublishedYear { get; set; }
    }
}
