using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PortalCorporativo.Models;

namespace PortalCorporativo.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        var servicos = new List<ServicoModel>
        {
            new()
            {
                Id = 1,
                Nome = "Consultoria Empresarial",
                Descricao = "Analise e orientação para melhoria de processos corporativos.",
                Preco = 850.00m,
                Disponivel = true
            },
            new()
            {
                Id = 2,
                Nome = "Treinamento de Equipes",
                Descricao = "Capacitação personalizada para times administrativos e operacionais.",
                Preco = 1200.00m,
                Disponivel = true
            },
            new()
            {
                Id = 3,
                Nome = "Suporte Tecnico Premium",
                Descricao = "Atendimento especializado para sistemas internos da empresa.",
                Preco = 450.00m,
                Disponivel = false
            }
        };

        return View(servicos);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
