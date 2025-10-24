namespace VeniceOrders.Application.DTOs;

public class CriarPedidoRequest
{
    public Guid ClienteId { get; set; }
    public List<ItemPedidoDto> Itens { get; set; } = new();
}

public class ItemPedidoDto
{
    public string Produto { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
}

