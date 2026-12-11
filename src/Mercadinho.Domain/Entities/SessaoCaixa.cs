namespace Mercadinho.Domain.Entities;

public class SessaoCaixa
{
    public int Id { get; set; }
    public DateTime DataAbertura { get; set; } = DateTime.Now;
    public decimal ValorAbertura { get; set; }
    
    public DateTime? DataFechamento { get; set; }
    public decimal? ValorFechamento { get; set; } // O valor físico contado na gaveta
    public decimal? ValorEsperado { get; set; }   // O valor calculado pelo sistema
    
    public bool Fechado { get; set; } = false;

    // Navegação
    public ICollection<LancamentoCaixa> Lancamentos { get; set; } = new List<LancamentoCaixa>();
}