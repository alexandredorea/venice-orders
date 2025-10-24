namespace VeniceOrders.Application.DTOs;

public class PedidoResponse
{
    public Guid Id { get; set; }
    public Guid ClienteId { get; set; }
    public DateTime Data { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<ItemPedidoDto> Itens { get; set; } = new();
    public decimal ValorTotal { get; set; }
}

