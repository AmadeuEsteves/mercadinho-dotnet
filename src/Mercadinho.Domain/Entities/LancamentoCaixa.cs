using Mercadinho.Domain.Enums;

namespace Mercadinho.Domain.Entities;

public class LancamentoCaixa
{
    public int Id { get; set; }
    public int SessaoCaixaId { get; set; }
    public SessaoCaixa SessaoCaixa { get; set; } = null!;

    public DateTime Data { get; set; } = DateTime.Now;
    public TipoLancamentoCaixa Tipo { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
}