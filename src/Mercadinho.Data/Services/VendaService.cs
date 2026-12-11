using Mercadinho.Data.Context;
using Mercadinho.Domain.Entities;
using Mercadinho.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Mercadinho.Data.Services;

public class VendaService
{
    private readonly AppDbContext _context;

    public VendaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Venda> RegistrarVendaAsync(Venda venda)
    {
        // Inicia uma transação para garantir a integridade dos dados
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
          {
            // Adicione no início da função RegistrarVendaAsync
            var caixaAberto = await _context.SessoesCaixa.FirstOrDefaultAsync(c => !c.Fechado);
            if (caixaAberto == null)
                throw new Exception("O caixa está fechado. Abra o caixa antes de realizar vendas.");

            venda.SessaoCaixaId = caixaAberto.Id; // Vincula a venda ao caixa aberto
            // 1. Validações Básicas
            if (venda.Itens == null || !venda.Itens.Any())
                throw new Exception("Não é possível registrar uma venda sem itens.");

            // Calcula o total da venda com base nos itens
            venda.Total = venda.Itens.Sum(i => i.Quantidade * i.PrecoUnitario);
            
            // Calcula quanto foi pago
            venda.ValorPago = venda.Pagamentos?.Sum(p => p.Valor) ?? 0;
            
            // Calcula o valor que ficou para trás (fiado)
            venda.ValorAPrazo = venda.Total - venda.ValorPago;

            // 2. Validações de Fiado
            if (venda.ValorAPrazo > 0)
            {
                if (venda.PessoaId == 1) // 1 = Diversos
                    throw new Exception("Venda a prazo (fiado) exige um cliente identificado.");

                var pessoa = await _context.Pessoas.FindAsync(venda.PessoaId);
                if (pessoa == null)
                    throw new Exception("Cliente não encontrado.");

                if (pessoa.BloqueadoParaFiado)
                    throw new Exception("Este cliente está bloqueado para compras a prazo.");

                // Calcula o saldo devedor atual do cliente
                var saldoDevedor = await _context.ContasFinanceiras
                    .Where(c => c.PessoaId == venda.PessoaId
                             && c.Tipo == TipoConta.Receber
                             && c.Status == StatusConta.Pendente)
                    .SumAsync(c => c.Valor);

                if (saldoDevedor + venda.ValorAPrazo > pessoa.LimiteCredito)
                    throw new Exception($"Limite de crédito excedido. Limite: {pessoa.LimiteCredito:C}, Saldo Devedor: {saldoDevedor:C}");
            }

            // 3. Baixa de Estoque e Preparação dos Itens
            foreach (var item in venda.Itens)
            {
                var produto = await _context.Produtos.FindAsync(item.ProdutoId);
                if (produto == null)
                    throw new Exception($"Produto ID {item.ProdutoId} não encontrado.");

                if (produto.EstoqueAtual < item.Quantidade)
                    throw new Exception($"Estoque insuficiente para o produto: {produto.Nome}");

                produto.EstoqueAtual -= item.Quantidade;
                item.Subtotal = item.Quantidade * item.PrecoUnitario;
            }

            // 4. Salva a Venda e os Pagamentos (o EF Core salva em cascata)
            _context.Vendas.Add(venda);
            await _context.SaveChangesAsync(); // Salva para gerar o ID da Venda

            // 5. Gera a Conta a Receber (se houver fiado)
            if (venda.ValorAPrazo > 0)
            {
                var contaFiado = new ContaFinanceira
                {
                    PessoaId = venda.PessoaId,
                    Tipo = TipoConta.Receber,
                    Descricao = $"Venda a prazo - Ref. Venda #{venda.Id}",
                    Valor = venda.ValorAPrazo,
                    DataVencimento = DateTime.Now.AddDays(30), // Exemplo: vencimento em 30 dias
                    Status = StatusConta.Pendente,
                    VendaId = venda.Id
                };
                _context.ContasFinanceiras.Add(contaFiado);
            }

            // 6. Salva as alterações finais no banco
            await _context.SaveChangesAsync();

            // Confirma a transação no banco de dados
            await transaction.CommitAsync();

            return venda;
        }
        catch (Exception)
        {
            // Se der qualquer erro, desfaz tudo que foi feito no banco até aqui
            await transaction.RollbackAsync();
            throw;
        }
    }
}