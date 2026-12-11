namespace Mercadinho.Domain.Entities;

public class Venda
{
    public int Id { get; set; }
    
    public int SessaoCaixaId { get; set; } // Vínculo com o caixa aberto
    public SessaoCaixa SessaoCaixa { get; set; } = null!;

    public int PessoaId { get; set; }
    public Pessoa Pessoa { get; set; } = null!;
    
    public DateTime Data { get; set; } = DateTime.Now;
    public decimal Total { get; set; }
    public decimal ValorPago { get; set; }
    public decimal ValorAPrazo { get; set; }

    public ICollection<ItemVenda> Itens { get; set; } = new List<ItemVenda>();
    public ICollection<PagamentoVenda> Pagamentos { get; set; } = new List<PagamentoVenda>();
    public ICollection<ContaFinanceira> ContasGeradas { get; set; } = new List<ContaFinanceira>();
}