
using Microsoft.AspNetCore.Mvc;
using DocFlow.Application;

namespace DocFlow.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IDocumentRepository _repo;
        public HomeController(IDocumentRepository repo) { _repo = repo; }

        public async Task<IActionResult> Index()
        {
            var docs = await _repo.GetAllAsync();
            return View(docs);
        }
    }
}
