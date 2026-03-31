using Atividade.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Atividade.Repositories;

namespace Atividade.Controllers
{
    public class HomeController : Controller
    {

        private readonly IProjetoRepository _repository;

        public HomeController(IProjetoRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            var projetos = _repository.GetAll();
            return View(projetos);
        }

        public IActionResult Create()
        {
            var projeto = new Projeto
            {
                Ano = DateTime.Now.Year
            };

            return View(projeto);
        }

        [HttpPost]
        public IActionResult Create(Projeto projeto)
        {
            projeto.Ano = DateTime.Now.Year;

            if (!ModelState.IsValid)
            {
                return View(projeto);
            }

            _repository.Add(projeto);

            return RedirectToAction("Index");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
