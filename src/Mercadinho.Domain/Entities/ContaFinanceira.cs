using Mercadinho.Domain.Enums;

namespace Mercadinho.Domain.Entities;

public class ContaFinanceira
{
    public int Id { get; set; }
    public int PessoaId { get; set; }
    public Pessoa Pessoa { get; set; } = null!;

    public TipoConta Tipo { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateTime DataVencimento { get; set; }
    public DateTime? DataPagamento { get; set; }
    public StatusConta Status { get; set; } = StatusConta.Pendente;

    // Vínculo opcional (se a conta foi gerada por uma venda fiado)
    public int? VendaId { get; set; }
    public Venda? Venda { get; set; }
}