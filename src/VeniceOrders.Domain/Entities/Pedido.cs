namespace VeniceOrders.Domain.Entities;

public class Pedido
{
    public Guid Id { get; private set; }
    public Guid ClienteId { get; private set; }
    public DateTime Data { get; private set; }
    public StatusPedido Status { get; private set; }

    private Pedido() { }

    public Pedido(Guid clienteId)
    {
        Id = Guid.NewGuid();
        ClienteId = clienteId;
        Data = DateTime.UtcNow;
        Status = StatusPedido.Criado;
    }

    public void AtualizarStatus(StatusPedido novoStatus)
    {
        Status = novoStatus;
    }
}

public enum StatusPedido
{
    Criado = 1,
    EmProcessamento = 2,
    Confirmado = 3,
    Cancelado = 4
}

