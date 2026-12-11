using Mercadinho.Domain.Enums;

namespace Mercadinho.Domain.Entities;

public class PagamentoVenda
{
    public int Id { get; set; }
    public int VendaId { get; set; }
    public Venda Venda { get; set; } = null!;

    public FormaPagamento Forma { get; set; }
    public decimal Valor { get; set; }
}