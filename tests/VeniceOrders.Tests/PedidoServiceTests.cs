using FluentAssertions;
using Moq;
using VeniceOrders.Application.DTOs;
using VeniceOrders.Application.Events;
using VeniceOrders.Application.Services;
using VeniceOrders.Domain.Entities;
using VeniceOrders.Domain.Interfaces;

namespace VeniceOrders.Tests;

public class PedidoServiceTests
{
    private readonly Mock<IPedidoRepository> _pedidoRepositoryMock;
    private readonly Mock<IItemPedidoRepository> _itemPedidoRepositoryMock;
    private readonly Mock<ICacheService> _cacheServiceMock;
    private readonly Mock<IMessagePublisher> _messagePublisherMock;
    private readonly PedidoService _pedidoService;

    public PedidoServiceTests()
    {
        _pedidoRepositoryMock = new Mock<IPedidoRepository>();
        _itemPedidoRepositoryMock = new Mock<IItemPedidoRepository>();
        _cacheServiceMock = new Mock<ICacheService>();
        _messagePublisherMock = new Mock<IMessagePublisher>();

        _pedidoService = new PedidoService(
            _pedidoRepositoryMock.Object,
            _itemPedidoRepositoryMock.Object,
            _cacheServiceMock.Object,
            _messagePublisherMock.Object
        );
    }

    [Fact]
    public async Task CriarPedidoAsync_DeveCriarPedidoComSucesso()
    {
        // Arrange
        var clienteId = Guid.NewGuid();
        var request = new CriarPedidoRequest
        {
            ClienteId = clienteId,
            Itens = new List<ItemPedidoDto>
            {
                new ItemPedidoDto { Produto = "Produto A", Quantidade = 2, PrecoUnitario = 50.00m },
                new ItemPedidoDto { Produto = "Produto B", Quantidade = 1, PrecoUnitario = 100.00m }
            }
        };

        _pedidoRepositoryMock
            .Setup(x => x.CriarAsync(It.IsAny<Pedido>()))
            .ReturnsAsync((Pedido p) => p);

        _itemPedidoRepositoryMock
            .Setup(x => x.CriarItensAsync(It.IsAny<List<ItemPedido>>()))
            .Returns(Task.CompletedTask);

        _messagePublisherMock
            .Setup(x => x.PublishAsync(It.IsAny<string>(), It.IsAny<PedidoCriadoEvent>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _pedidoService.CriarPedidoAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.ClienteId.Should().Be(clienteId);
        result.Itens.Should().HaveCount(2);
        result.ValorTotal.Should().Be(200.00m);
        result.Status.Should().Be("Criado");

        _pedidoRepositoryMock.Verify(x => x.CriarAsync(It.IsAny<Pedido>()), Times.Once);
        _itemPedidoRepositoryMock.Verify(x => x.CriarItensAsync(It.IsAny<List<ItemPedido>>()), Times.Once);
        _messagePublisherMock.Verify(x => x.PublishAsync("pedido-criado", It.IsAny<PedidoCriadoEvent>()), Times.Once);
    }

    [Fact]
    public async Task ObterPedidoPorIdAsync_DeveRetornarPedidoDoCache_QuandoExistirNoCache()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var pedidoCache = new PedidoResponse
        {
            Id = pedidoId,
            ClienteId = Guid.NewGuid(),
            Data = DateTime.UtcNow,
            Status = "Criado",
            Itens = new List<ItemPedidoDto>
            {
                new ItemPedidoDto { Produto = "Produto A", Quantidade = 1, PrecoUnitario = 50.00m }
            },
            ValorTotal = 50.00m
        };

        _cacheServiceMock
            .Setup(x => x.GetAsync<PedidoResponse>($"pedido:{pedidoId}"))
            .ReturnsAsync(pedidoCache);

        // Act
        var result = await _pedidoService.ObterPedidoPorIdAsync(pedidoId);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(pedidoCache);
        
        _pedidoRepositoryMock.Verify(x => x.ObterPorIdAsync(It.IsAny<Guid>()), Times.Never);
        _cacheServiceMock.Verify(x => x.GetAsync<PedidoResponse>($"pedido:{pedidoId}"), Times.Once);
    }
}

