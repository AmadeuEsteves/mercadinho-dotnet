using Mercadinho.Domain.Entities;

namespace Mercadinho.Web.ViewModels;

public class FechamentoCaixaViewModel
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