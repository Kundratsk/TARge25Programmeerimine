using Microsoft.AspNetCore.Mvc;
using TARge25shop.Core.Dto;
using TARge25shop.Core.ServiceInterface;
using TARge25shop.Models.Reader;

namespace TARge25shop.Controllers
{
    public class ReaderController : Controller
    {
        private readonly IReaderServices _readerServices;

        public ReaderController(IReaderServices readerServices)
        {
            _readerServices = readerServices;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var readers = await _readerServices.GetAllAsync();

            var result = readers.Select(x => new ReaderIndexViewModel
            {
                Id = x.Id,
                FullName = x.FullName,
                Email = x.Email
            }).ToList();

            return View(result);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new ReaderCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReaderCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var dto = new ReaderDto
            {
                FullName = model.FullName,
                Email = model.Email
            };

            var result = await _readerServices.Create(dto);

            if (result == null)
            {
                ModelState.AddModelError(string.Empty,
                    "Unable to create reader.");

                return View(model);
            }

            TempData["SuccessMessage"] = "Reader successfully created.";

            return RedirectToAction(nameof(Index));
        }
    }
}