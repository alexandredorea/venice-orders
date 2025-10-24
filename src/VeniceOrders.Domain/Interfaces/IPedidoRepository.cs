using VeniceOrders.Domain.Entities;

namespace VeniceOrders.Domain.Interfaces;

public interface IPedidoRepository
{
    Task<Pedido> CriarAsync(Pedido pedido);
    Task<Pedido?> ObterPorIdAsync(Guid id);
}

