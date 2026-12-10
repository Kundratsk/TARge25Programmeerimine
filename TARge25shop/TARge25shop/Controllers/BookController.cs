using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TARge25shop.ApplicationServices.Services;
using TARge25shop.Core.Domain;
using TARge25shop.Core.Dto;
using TARge25shop.Core.ServiceInterface;
using TARge25shop.Data;
using TARge25shop.Models.Library.Book;

namespace TARge25shop.Controllers
{
    public class BookController : Controller
    {

        private readonly IBookServices _bookServices;

        public BookController(IBookServices bookServices)
        {
            _bookServices = bookServices;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? title, string? author, int? year, bool unavailable = false)
        {
            IEnumerable<Book> books;

            if (!string.IsNullOrWhiteSpace(title))
            {
                books = await _bookServices.GetByTitle(title);
            }
            else if (!string.IsNullOrWhiteSpace(author))
            {
                books = await _bookServices.GetByAuthor(author);
            }
            else if (year.HasValue)
            {
                books = await _bookServices.GetByYear(year.Value);
            }
            else if (unavailable)
            {
                books = await _bookServices.GetUnavailableBooks();
            }
            else
            {
                books = await _bookServices.GetAllAsync();
            }

            var result = books.Select(x => new BookIndexViewModel
            {
                Id = x.Id,
                Title = x.Title,
                Author = x.Author,
                IsAvailable = x.IsAvailable,
                PublishedYear = x.PublishedYear
            }).ToList();

            return View(result);
        }
        [HttpGet]
        public IActionResult Create()
        {
            BookCreateUpdateViewModel result = new();

            return View("CreateUpdate", result);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookCreateUpdateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("CreateUpdate", model);
            }
            var dto = new BookDto
            {
                Title = model.Title,
                Author = model.Author,
                PublishedYear = model.PublishedYear
            };

            await _bookServices.Create(dto);

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Update(Guid id)
        {
            //Leia raamat _bookServices.DetailAsync(id) abil.
            var book = await _bookServices.DetailAsync(id);


            //Kui raamatut ei leita, tagasta NotFound().
            if (book == null)
            {
                return NotFound();
            }
            //Loo BookCreateUpdateViewModel objekt.
            //Kanna raamatu andmed ViewModelisse, sealhulgas Id.
            var model = new BookCreateUpdateViewModel
            {
                Id = book.Id,
                Author = book.Author,
                Title = book.Title,
                PublishedYear = book.PublishedYear

            };
            //Tagasta CreateUpdate vaade koos ViewModeliga.
            return View("CreateUpdate", model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(BookCreateUpdateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("CreateUpdate", model);
            }
            var dto = new BookDto
            {
                Id = model.Id,
                Author = model.Author,
                Title = model.Title,
                PublishedYear = model.PublishedYear
            };

            var result = await _bookServices.Update(dto);

            if (result == null)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));


        }
        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var book = await _bookServices.DetailAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            var vm = new BookDeleteViewModel
            {
                Id = book.Id,
                Author = book.Author,
                Title = book.Title,
                PublishedYear = book.PublishedYear,
            };
            return View(vm);
        }
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            try
            {
                var result = await _bookServices.Delete(id);

                if (result == null)
                {
                    return NotFound();
                }

                TempData["SuccessMessage"] = "Book successfully deleted.";
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                var book = await _bookServices.DetailAsync(id);

                if (book == null)
                {
                    return NotFound();
                }

                var vm = new BookDeleteViewModel
                {
                    Id = book.Id,
                    Author = book.Author,
                    Title = book.Title,
                    PublishedYear = book.PublishedYear
                };

                return View("Delete", vm);
            }

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]

        public async Task<IActionResult> Details(Guid id)
        {
            var book = await _bookServices.DetailAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            var vm = new BookDetailViewModel
            {
                Id = book.Id,
                Author = book.Author,
                Title = book.Title,
                PublishedYear = book.PublishedYear,
                IsAvailable = book.IsAvailable
            };
            return View(vm);
        }
    }
}
