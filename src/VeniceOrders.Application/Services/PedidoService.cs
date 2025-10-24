using VeniceOrders.Application.DTOs;
using VeniceOrders.Application.Events;
using VeniceOrders.Application.Interfaces;
using VeniceOrders.Domain.Entities;
using VeniceOrders.Domain.Interfaces;

namespace VeniceOrders.Application.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IItemPedidoRepository _itemPedidoRepository;
    private readonly ICacheService _cacheService;
    private readonly IMessagePublisher _messagePublisher;

    public PedidoService(
        IPedidoRepository pedidoRepository,
        IItemPedidoRepository itemPedidoRepository,
        ICacheService cacheService,
        IMessagePublisher messagePublisher)
    {
        _pedidoRepository = pedidoRepository;
        _itemPedidoRepository = itemPedidoRepository;
        _cacheService = cacheService;
        _messagePublisher = messagePublisher;
    }

    public async Task<PedidoResponse> CriarPedidoAsync(CriarPedidoRequest request)
    {
        // Criar pedido no SQL Server
        var pedido = new Pedido(request.ClienteId);
        await _pedidoRepository.CriarAsync(pedido);

        // Criar itens no MongoDB
        var itens = request.Itens.Select(i => new ItemPedido
        {
            PedidoId = pedido.Id,
            Produto = i.Produto,
            Quantidade = i.Quantidade,
            PrecoUnitario = i.PrecoUnitario
        }).ToList();

        await _itemPedidoRepository.CriarItensAsync(itens);

        // Publicar evento na fila RabbitMQ
        var evento = new PedidoCriadoEvent
        {
            PedidoId = pedido.Id,
            ClienteId = pedido.ClienteId,
            DataCriacao = pedido.Data,
            ValorTotal = itens.Sum(i => i.CalcularSubtotal()),
            QuantidadeItens = itens.Count
        };

        await _messagePublisher.PublishAsync("pedido-criado", evento);

        // Retornar resposta
        return new PedidoResponse
        {
            Id = pedido.Id,
            ClienteId = pedido.ClienteId,
            Data = pedido.Data,
            Status = pedido.Status.ToString(),
            Itens = request.Itens,
            ValorTotal = evento.ValorTotal
        };
    }

    public async Task<PedidoResponse?> ObterPedidoPorIdAsync(Guid id)
    {
        // Tentar obter do cache
        var cacheKey = $"pedido:{id}";
        var pedidoCache = await _cacheService.GetAsync<PedidoResponse>(cacheKey);

        if (pedidoCache != null)
        {
            return pedidoCache;
        }

        // Buscar do banco
        var pedido = await _pedidoRepository.ObterPorIdAsync(id);
        if (pedido == null)
        {
            return null;
        }

        var itens = await _itemPedidoRepository.ObterPorPedidoIdAsync(id);

        var response = new PedidoResponse
        {
            Id = pedido.Id,
            ClienteId = pedido.ClienteId,
            Data = pedido.Data,
            Status = pedido.Status.ToString(),
            Itens = itens.Select(i => new ItemPedidoDto
            {
                Produto = i.Produto,
                Quantidade = i.Quantidade,
                PrecoUnitario = i.PrecoUnitario
            }).ToList(),
            ValorTotal = itens.Sum(i => i.CalcularSubtotal())
        };

        // Cachear por 2 minutos
        await _cacheService.SetAsync(cacheKey, response, TimeSpan.FromMinutes(2));

        return response;
    }
}

