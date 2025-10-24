using Microsoft.EntityFrameworkCore;
using VeniceOrders.Domain.Entities;
using VeniceOrders.Domain.Interfaces;
using VeniceOrders.Infrastructure.Data.SqlServer;

namespace VeniceOrders.Infrastructure.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly VeniceOrdersDbContext _context;

    public PedidoRepository(VeniceOrdersDbContext context)
    {
        _context = context;
    }

    public async Task<Pedido> CriarAsync(Pedido pedido)
    {
        await _context.Pedidos.AddAsync(pedido);
        await _context.SaveChangesAsync();
        return pedido;
    }

    public async Task<Pedido?> ObterPorIdAsync(Guid id)
    {
        return await _context.Pedidos.FirstOrDefaultAsync(p => p.Id == id);
    }
}

