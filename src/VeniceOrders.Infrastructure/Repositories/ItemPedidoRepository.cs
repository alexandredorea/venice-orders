using MongoDB.Driver;
using VeniceOrders.Domain.Entities;
using VeniceOrders.Domain.Interfaces;

namespace VeniceOrders.Infrastructure.Repositories;

public class ItemPedidoRepository : IItemPedidoRepository
{
    private readonly IMongoCollection<ItemPedido> _collection;

    public ItemPedidoRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<ItemPedido>("ItensPedido");
    }

    public async Task CriarItensAsync(List<ItemPedido> itens)
    {
        await _collection.InsertManyAsync(itens);
    }

    public async Task<List<ItemPedido>> ObterPorPedidoIdAsync(Guid pedidoId)
    {
        var filter = Builders<ItemPedido>.Filter.Eq(i => i.PedidoId, pedidoId);
        return await _collection.Find(filter).ToListAsync();
    }
}

