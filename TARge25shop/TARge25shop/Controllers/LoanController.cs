using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TARge25shop.Core.ServiceInterface;
using TARge25shop.Core.Domain;
using TARge25shop.Models.Loan;

namespace TARge25shop.Controllers
{
    public class LoanController : Controller
    {
        private readonly ILoanServices _loanServices;
        private readonly IBookServices _bookServices;
        private readonly IReaderServices _readerServices;

        public LoanController(
            ILoanServices loanServices,
            IBookServices bookServices,
            IReaderServices readerServices)
        {
            _loanServices = loanServices;
            _bookServices = bookServices;
            _readerServices = readerServices;
        }

        [HttpGet]
        public async Task<IActionResult> Index(Guid? readerId)
        {
            IEnumerable<Loan> loans;

            if (readerId.HasValue)
            {
                loans = await _loanServices
                    .GetLoansByReader(readerId.Value);
            }
            else
            {
                loans = await _loanServices.GetAllAsync();
            }

            var result = loans.Select(x => new LoanIndexViewModel
            {
                Id = x.Id,
                BookTitle = x.Book.Title,
                ReaderName = x.Reader.FullName,
                LoanDate = x.LoanDate,
                ReturnDate = x.ReturnDate
            }).ToList();

            var readers = await _readerServices.GetAllAsync();

            ViewBag.Readers = new SelectList(
                readers, "Id", "FullName", readerId);

            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = new LoanCreateViewModel();

            await LoadSelectLists(vm);

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            LoanCreateViewModel model)
        {
            if (!ModelState.IsValid ||
                !model.BookId.HasValue ||
                !model.ReaderId.HasValue)
            {
                await LoadSelectLists(model);
                return View(model);
            }

            try
            {
                var result = await _loanServices.BorrowBook(
                    model.BookId.Value,
                    model.ReaderId.Value);

                if (result == null)
                {
                    ModelState.AddModelError(string.Empty,
                        "Unable to borrow book.");

                    await LoadSelectLists(model);
                    return View(model);
                }

                TempData["SuccessMessage"] =
                    "Book successfully borrowed.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                await LoadSelectLists(model);

                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReturnBook(Guid id)
        {
            try
            {
                var result = await _loanServices.ReturnBook(id);

                if (result == null)
                {
                    return NotFound();
                }

                TempData["SuccessMessage"] =
                    "Book successfully returned.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadSelectLists(
            LoanCreateViewModel model)
        {
            var books = await _bookServices.GetAllAsync();
            var readers = await _readerServices.GetAllAsync();

            model.Books = books
                .Where(x => x.IsAvailable)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Title
                }).ToList();

            model.Readers = readers
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.FullName
                }).ToList();
        }
    }
}