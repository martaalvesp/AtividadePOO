/*using Microsoft.AspNetCore.Mvc;
using Atividade.Models;
using Atividade.Repositories;

public class ProjetoController : Controller
{
    private readonly IProjetoRepository _repository;

    public ProjetoController(IProjetoRepository repository)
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
}*/