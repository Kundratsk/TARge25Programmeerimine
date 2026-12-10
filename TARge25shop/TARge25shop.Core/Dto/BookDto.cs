

namespace TARge25shop.Core.Dto
{
    public class BookDto
    {

    public Guid? Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;
        public int? PublishedYear { get; set; }

    }
}
