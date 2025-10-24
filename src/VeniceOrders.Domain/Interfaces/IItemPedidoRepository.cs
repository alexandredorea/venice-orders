using VeniceOrders.Domain.Entities;

namespace VeniceOrders.Domain.Interfaces;

public interface IItemPedidoRepository
{
    Task CriarItensAsync(List<ItemPedido> itens);
    Task<List<ItemPedido>> ObterPorPedidoIdAsync(Guid pedidoId);
}

