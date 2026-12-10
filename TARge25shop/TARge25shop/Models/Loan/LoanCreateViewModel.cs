using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TARge25shop.Models.Loan
{
    public class LoanCreateViewModel
    {
        [Required]
        [Display(Name = "Book")]
        public Guid? BookId { get; set; }

        [Required]
        [Display(Name = "Reader")]
        public Guid? ReaderId { get; set; }

        [ValidateNever]
        public List<SelectListItem> Books { get; set; } = new();

        [ValidateNever]
        public List<SelectListItem> Readers { get; set; } = new();
    }
}