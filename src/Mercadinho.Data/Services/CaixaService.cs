using Mercadinho.Data.Context;
using Mercadinho.Domain.Entities;
using Mercadinho.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Mercadinho.Data.Services;

// DTO para transportar o resumo do caixa sem usar 'dynamic'
public class CaixaResumoDto
{
    public SessaoCaixa Sessao { get; set; } = null!;
    public decimal TotalVendas { get; set; }
    public decimal Dinheiro { get; set; }
    public decimal Pix { get; set; }
    public decimal Debito { get; set; }
    public decimal Credito { get; set; }
    public decimal Fiado { get; set; }
    public decimal Suprimentos { get; set; }
    public decimal Sangrias { get; set; }
    public decimal DinheiroEsperado { get; set; }
    public List<LancamentoCaixa> Lancamentos { get; set; } = new();
}

public class CaixaService
{
    private readonly AppDbContext _context;

    public CaixaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<SessaoCaixa?> ObterCaixaAbertoAsync()
    {
        return await _context.SessoesCaixa
            .FirstOrDefaultAsync(c => !c.Fechado);
    }

    public async Task<SessaoCaixa> AbrirCaixaAsync(decimal valorAbertura)
    {
        if (await ObterCaixaAbertoAsync() != null)
            throw new Exception("Já existe um caixa aberto. Feche o caixa atual antes de abrir um novo.");

        var sessao = new SessaoCaixa
        {
            ValorAbertura = valorAbertura,
            DataAbertura = DateTime.Now
        };

        _context.SessoesCaixa.Add(sessao);
        await _context.SaveChangesAsync();
        
        return sessao;
    }

    public async Task<CaixaResumoDto> ObterResumoCaixaAsync(int sessaoId)
    {
        var sessao = await _context.SessoesCaixa.FindAsync(sessaoId);
        if (sessao == null) throw new Exception("Sessão não encontrada.");

        // Busca todas as vendas da sessão com seus pagamentos
        var vendas = await _context.Vendas
            .Include(v => v.Pagamentos)
            .Where(v => v.SessaoCaixaId == sessaoId)
            .ToListAsync();

        // Separa os totais por forma de pagamento (pegando todos os pagamentos, inclusive mistos)
        var dinheiro = vendas.SelectMany(v => v.Pagamentos).Where(p => p.Forma == FormaPagamento.Dinheiro).Sum(p => p.Valor);
        var pix = vendas.SelectMany(v => v.Pagamentos).Where(p => p.Forma == FormaPagamento.Pix).Sum(p => p.Valor);
        var debito = vendas.SelectMany(v => v.Pagamentos).Where(p => p.Forma == FormaPagamento.CartaoDebito).Sum(p => p.Valor);
        var credito = vendas.SelectMany(v => v.Pagamentos).Where(p => p.Forma == FormaPagamento.CartaoCredito).Sum(p => p.Valor);
        var fiado = vendas.Sum(v => v.ValorAPrazo);

        // Movimentações manuais
        var lancamentos = await _context.LancamentosCaixa.Where(l => l.SessaoCaixaId == sessaoId).ToListAsync();
        var suprimentos = lancamentos.Where(l => l.Tipo == TipoLancamentoCaixa.Entrada).Sum(l => l.Valor);
        var sangrias = lancamentos.Where(l => l.Tipo == TipoLancamentoCaixa.Saida).Sum(l => l.Valor);

        // Cálculo: Abertura + Dinheiro na gaveta + Entradas - Saídas
        var dinheiroEsperado = sessao.ValorAbertura + dinheiro + suprimentos - sangrias;

        return new CaixaResumoDto
        {
            Sessao = sessao,
            TotalVendas = vendas.Sum(v => v.Total),
            Dinheiro = dinheiro,
            Pix = pix,
            Debito = debito,
            Credito = credito,
            Fiado = fiado,
            Suprimentos = suprimentos,
            Sangrias = sangrias,
            DinheiroEsperado = dinheiroEsperado,
            Lancamentos = lancamentos
        };
    }

    public async Task RegistrarMovimentacaoAsync(int sessaoId, TipoLancamentoCaixa tipo, string descricao, decimal valor)
    {
        var sessao = await _context.SessoesCaixa.FindAsync(sessaoId);
        if (sessao == null || sessao.Fechado)
            throw new Exception("Sessão de caixa inválida ou já fechada.");

        var lancamento = new LancamentoCaixa
        {
            SessaoCaixaId = sessaoId,
            Tipo = tipo,
            Descricao = descricao,
            Valor = valor,
            Data = DateTime.Now
        };

        _context.LancamentosCaixa.Add(lancamento);
        await _context.SaveChangesAsync();
    }

    public async Task FecharCaixaAsync(int sessaoId, decimal valorFechamento)
    {
        var sessao = await _context.SessoesCaixa.FindAsync(sessaoId);
        if (sessao == null) throw new Exception("Sessão não encontrada.");

        var resumo = await ObterResumoCaixaAsync(sessaoId);

        sessao.ValorEsperado = resumo.DinheiroEsperado;
        sessao.ValorFechamento = valorFechamento;
        sessao.DataFechamento = DateTime.Now;
        sessao.Fechado = true;

        await _context.SaveChangesAsync();
    }
}