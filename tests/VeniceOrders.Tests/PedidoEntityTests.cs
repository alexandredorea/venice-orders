using FluentAssertions;
using VeniceOrders.Domain.Entities;

namespace VeniceOrders.Tests;

public class PedidoEntityTests
{
    [Fact]
    public void Pedido_DeveCriarComStatusCriado()
    {
        // Arrange
        var clienteId = Guid.NewGuid();

        // Act
        var pedido = new Pedido(clienteId);

        // Assert
        pedido.Id.Should().NotBeEmpty();
        pedido.ClienteId.Should().Be(clienteId);
        pedido.Status.Should().Be(StatusPedido.Criado);
        pedido.Data.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void AtualizarStatus_DeveAlterarStatusDoPedido()
    {
        // Arrange
        var pedido = new Pedido(Guid.NewGuid());
        var novoStatus = StatusPedido.Confirmado;

        // Act
        pedido.AtualizarStatus(novoStatus);

        // Assert
        pedido.Status.Should().Be(StatusPedido.Confirmado);
    }

    [Fact]
    public void ItemPedido_DeveCalcularSubtotalCorretamente()
    {
        // Arrange
        var item = new ItemPedido
        {
            PedidoId = Guid.NewGuid(),
            Produto = "Produto Teste",
            Quantidade = 3,
            PrecoUnitario = 25.50m
        };

        // Act
        var subtotal = item.CalcularSubtotal();

        // Assert
        subtotal.Should().Be(76.50m);
    }
}

