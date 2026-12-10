using System.ComponentModel.DataAnnotations;

namespace TARge25shop.Models.Library.Book
{
    public class BookCreateUpdateViewModel
    {
        public Guid? Id { get; set; }
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Author { get; set; } = string.Empty;
        public int? PublishedYear { get; set; }
    }
}
