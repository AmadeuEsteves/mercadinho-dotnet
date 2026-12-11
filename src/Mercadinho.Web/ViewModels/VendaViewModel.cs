using Mercadinho.Domain.Entities;

namespace Mercadinho.Web.ViewModels;

public class VendaViewModel
{
    public Venda Venda { get; set; } = new Venda();
    
    // Para os clientes, vamos usar a entidade real para poder buscar pelo nome no HTML
    public List<Pessoa> Clientes { get; set; } = new List<Pessoa>();
    
    // Para os produtos, usamos a entidade real para termos acesso ao Preço e ao Código de Barras no JS
    public List<Produto> Produtos { get; set; } = new List<Produto>();
}