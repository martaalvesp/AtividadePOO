using Atividade.Models;
using Atividade.Repositories;

public class InMemoryProjetoRepository : IProjetoRepository
{
    private readonly List<Projeto> _projetos = new List<Projeto>()
    {
        new Projeto
        {
            Nome = "Sistema de Vendas",
            Sigla = "SV",
            Status = true,
            Ano = 2024
        },
        new Projeto
        {
            Nome = "App Mobile",
            Sigla = "AM",
            Status = true,
            Ano = 2025
        }
    };

    public List<Projeto> GetAll()
    {
        return _projetos;
    }

    public void Add(Projeto projeto)
    {
        _projetos.Add(projeto);
    }
}