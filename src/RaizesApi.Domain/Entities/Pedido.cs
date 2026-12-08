using RaizesApi.Domain.Enums;

namespace RaizesApi.Domain.Entities;

public class Pedido
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int UnidadeId { get; set; }
    public CanalPedido CanalPedido { get; set; }
    public StatusPedido Status { get; set; } = StatusPedido.AguardandoPagamento;
    public decimal Total { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public Usuario Cliente { get; set; } = null!;
    public Unidade Unidade { get; set; } = null!;
    public ICollection<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
    public Pagamento? Pagamento { get; set; }
}