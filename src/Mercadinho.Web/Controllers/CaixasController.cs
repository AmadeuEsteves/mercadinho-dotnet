using Mercadinho.Data.Services;
using Mercadinho.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Mercadinho.Web.Controllers;

public class CaixasController : Controller
{
    private readonly CaixaService _caixaService;

    public CaixasController(CaixaService caixaService)
    {
        _caixaService = caixaService;
    }

    public async Task<IActionResult> Index()
    {
        var caixa = await _caixaService.ObterCaixaAbertoAsync();
        
        if (caixa == null)
        {
            return View((CaixaResumoDto?)null); // Se não tem caixa, passa nulo
        }

        // Se tem caixa aberto, busca o resumo completo (com as movimentações)
        var resumo = await _caixaService.ObterResumoCaixaAsync(caixa.Id);
        return View(resumo);
    }

    [HttpPost]
    public async Task<IActionResult> Abrir(decimal valorAbertura)
    {
        try
        {
            await _caixaService.AbrirCaixaAsync(valorAbertura);
            TempData["Sucesso"] = "Caixa aberto com sucesso!";
        }
        catch (Exception ex)
        {
            TempData["Erro"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    // Action para Sangria/Suprimento
    [HttpPost]
    public async Task<IActionResult> Movimentar(int id, TipoLancamentoCaixa tipo, string descricao, decimal valor)
    {
        try
        {
            await _caixaService.RegistrarMovimentacaoAsync(id, tipo, descricao, valor);
            TempData["Sucesso"] = tipo == TipoLancamentoCaixa.Entrada ? "Suprimento registrado com sucesso!" : "Sangria registrada com sucesso!";
        }
        catch (Exception ex)
        {
            TempData["Erro"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    // Action que carrega a tela de conferência antes de fechar
    public async Task<IActionResult> Fechamento(int id)
    {
        try
        {
            var resumo = await _caixaService.ObterResumoCaixaAsync(id);
            return View(resumo);
        }
        catch (Exception ex)
        {
            TempData["Erro"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    // Action que efetiva o fechamento após o operador digitar o valor
    [HttpPost]
    public async Task<IActionResult> ConfirmarFechamento(int id, decimal valorFechamento)
    {
        try
        {
            await _caixaService.FecharCaixaAsync(id, valorFechamento);
            TempData["Sucesso"] = "Caixa fechado com sucesso!";
        }
        catch (Exception ex)
        {
            TempData["Erro"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}