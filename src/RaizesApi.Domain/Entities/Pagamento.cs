using RaizesApi.Domain.Enums;

namespace RaizesApi.Domain.Entities;

public class Pagamento
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public string FormaPagamento { get; set; } = "MOCK";
    public StatusPagamento Status { get; set; } = StatusPagamento.Pendente;
    public string? PayloadRetorno { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public Pedido Pedido { get; set; } = null!;
}