using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminCategoryController : Controller
    {
        private readonly IGenreService _genreService;

        public AdminCategoryController(IGenreService genreService)
        {
            _genreService = genreService;
        }

        public IActionResult CategoryList()
        {
            var values = _genreService.TGetAll();
            return View(values);
        }
    }
}
