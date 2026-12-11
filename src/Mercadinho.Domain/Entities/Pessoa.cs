namespace Mercadinho.Domain.Entities;

public class Pessoa
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Documento { get; set; }
    public string? Telefone { get; set; }
    public string? Email { get; set; }
    public bool Ativo { get; set; } = true;

    // Controle de crédito (nome limpo)
    public decimal LimiteCredito { get; set; }
    public bool BloqueadoParaFiado { get; set; }

    // Navegação
    public ICollection<Venda> Vendas { get; set; } = new List<Venda>();
    public ICollection<ContaFinanceira> ContasFinanceiras { get; set; } = new List<ContaFinanceira>();
}