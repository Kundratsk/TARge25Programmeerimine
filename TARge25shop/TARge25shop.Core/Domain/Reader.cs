using System.ComponentModel.DataAnnotations;

namespace TARge25shop.Core.Domain
{
    public class Reader
    {
        public Guid Id { get; set; }
        [Required]
        public string FullName { get; set; } = string.Empty;
        public ICollection<Loan> Loans { get; set; }
        = new List<Loan>();
        public string Email { get; set; } = string.Empty;
    }
}
