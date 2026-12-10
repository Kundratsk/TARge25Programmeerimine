using System.ComponentModel.DataAnnotations;

namespace TARge25shop.Models.Library.Book
{
    public class BookDeleteViewModel
    {
        public Guid? Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int? PublishedYear { get; set; }
    }
}



