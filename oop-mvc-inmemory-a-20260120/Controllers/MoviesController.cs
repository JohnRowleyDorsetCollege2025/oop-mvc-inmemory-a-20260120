using Microsoft.AspNetCore.Mvc;
using oop_mvc_inmemory_a_20260120.Data;

namespace oop_mvc_inmemory_a_20260120.Controllers
{
    public class MoviesController : Controller
    {
        private readonly AppDbContext _db;

        public MoviesController(AppDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            var movies = _db.Movies.ToList();


            return View(movies);
        }
    }
}
