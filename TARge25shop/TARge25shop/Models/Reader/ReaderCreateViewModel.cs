using System.ComponentModel.DataAnnotations;

namespace TARge25shop.Models.Reader
{
    public class ReaderCreateViewModel
    {
        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}