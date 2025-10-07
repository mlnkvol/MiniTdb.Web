using Microsoft.AspNetCore.Mvc;
using MiniTdb.Web.Services;

namespace MiniTdb.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly DatabaseService _db;

        public HomeController(DatabaseService db) => _db = db;

        public IActionResult Index() => View(_db.Database);
    }
}
