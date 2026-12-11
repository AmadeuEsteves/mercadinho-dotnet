using Mercadinho.Data.Context;
using Mercadinho.Data.Services;
using Mercadinho.Domain.Entities;
using Mercadinho.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mercadinho.Web.Controllers;

public class VendasController : Controller
{
    private readonly AppDbContext _context;
    private readonly VendaService _vendaService;

    public VendasController(AppDbContext context, VendaService vendaService)
    {
        _context = context;
        _vendaService = vendaService;
    }

    public async Task<IActionResult> PDV()
    {
        var viewModel = new VendaViewModel
        {
            Clientes = await _context.Pessoas.Where(p => p.Ativo).ToListAsync(),
            Produtos = await _context.Produtos.Where(p => p.Ativo).ToListAsync()
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Registrar(Venda venda, string[] PagamentoForma, decimal[] PagamentoValor, int[] ProdutoId, decimal[] Quantidade, decimal[] PrecoUnitario)
    {
        try
        {
            venda.Itens = new List<ItemVenda>();
            for (int i = 0; i < ProdutoId.Length; i++)
            {
                venda.Itens.Add(new ItemVenda
                {
                    ProdutoId = ProdutoId[i],
                    Quantidade = Quantidade[i],
                    PrecoUnitario = PrecoUnitario[i]
                });
            }

            venda.Pagamentos = new List<PagamentoVenda>();
            for (int i = 0; i < PagamentoForma.Length; i++)
            {
                if (PagamentoValor[i] > 0)
                {
                    venda.Pagamentos.Add(new PagamentoVenda
                    {
                        Forma = (Mercadinho.Domain.Enums.FormaPagamento)int.Parse(PagamentoForma[i]),
                        Valor = PagamentoValor[i]
                    });
                }
            }

            await _vendaService.RegistrarVendaAsync(venda);

            TempData["Sucesso"] = $"Venda #{venda.Id} registrada com sucesso! Total: {venda.Total:C}";
            return RedirectToAction(nameof(PDV));
        }
        catch (Exception ex)
        {
            TempData["Erro"] = ex.Message;
            return RedirectToAction(nameof(PDV));
        }
    }
}