using VeniceOrders.Application.DTOs;

namespace VeniceOrders.Application.Interfaces;

public interface IPedidoService
{
    Task<PedidoResponse> CriarPedidoAsync(CriarPedidoRequest request);
    Task<PedidoResponse?> ObterPedidoPorIdAsync(Guid id);
}

