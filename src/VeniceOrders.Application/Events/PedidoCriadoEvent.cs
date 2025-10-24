namespace VeniceOrders.Application.Events;

public class PedidoCriadoEvent
{
    public Guid PedidoId { get; set; }
    public Guid ClienteId { get; set; }
    public DateTime DataCriacao { get; set; }
    public decimal ValorTotal { get; set; }
    public int QuantidadeItens { get; set; }
}

