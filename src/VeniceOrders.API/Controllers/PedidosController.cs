using System.Net.Mime;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeniceOrders.Application.Common;
using VeniceOrders.Application.DTOs;
using VeniceOrders.Application.Interfaces;

namespace VeniceOrders.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Consumes(MediaTypeNames.Application.Json)]
public sealed class PedidosController(IPedidoService pedidoService) : ControllerBase
{
    /// <summary>
    /// Cria um novo pedido
    /// </summary>
    /// <param name="request">Dados do pedido</param>
    /// <returns>Pedido criado</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResult<PedidoResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResult<PedidoResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResult<PedidoResponse>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CriarPedido([FromBody] CriarPedidoRequest request)
    {
        try
        {
            if (request.ClienteId == Guid.Empty)
            {
                return BadRequest(ApiResult<PedidoResponse>.FailureResult(
                    "ClienteId é obrigatório",
                    new List<ErrorDetail>
                    {
                        new ErrorDetail { Code = "PEDIDO_001", Message = "ClienteId não pode ser vazio" }
                    }
                ));
            }

            if (request.Itens == null || request.Itens.Count == 0)
            {
                return BadRequest(ApiResult<PedidoResponse>.FailureResult(
                    "O pedido deve conter pelo menos um item",
                    new List<ErrorDetail>
                    {
                        new ErrorDetail { Code = "PEDIDO_002", Message = "Lista de itens não pode ser vazia" }
                    }
                ));
            }

            var pedido = await pedidoService.CriarPedidoAsync(request);
            return CreatedAtAction(
                nameof(ObterPedido),
                new { id = pedido.Id },
                ApiResult<PedidoResponse>.SuccessResult(pedido, "Pedido criado com sucesso")
            );
        }
        catch (Exception ex)
        {
            return StatusCode(500, ApiResult<PedidoResponse>.FailureResult(
                "Erro ao criar pedido",
                new List<ErrorDetail>
                {
                    new ErrorDetail { Code = "PEDIDO_500", Message = ex.Message }
                }
            ));
        }
    }

    /// <summary>
    /// Obtém um pedido por ID (com cache de 2 minutos)
    /// </summary>
    /// <param name="id">ID do pedido</param>
    /// <returns>Dados do pedido</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResult<PedidoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResult<PedidoResponse>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResult<PedidoResponse>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ObterPedido(Guid id)
    {
        try
        {
            var pedido = await pedidoService.ObterPedidoPorIdAsync(id);

            if (pedido is null)
            {
                return NotFound(ApiResult<PedidoResponse>.FailureResult(
                    "Pedido não encontrado",
                    new List<ErrorDetail>
                    {
                        new ErrorDetail { Code = "PEDIDO_404", Message = $"Pedido com ID {id} não existe" }
                    }
                ));
            }

            return Ok(ApiResult<PedidoResponse>.SuccessResult(pedido, "Pedido encontrado com sucesso"));
        }
        catch (Exception ex)
        {
            return StatusCode(500, ApiResult<PedidoResponse>.FailureResult(
                "Erro ao buscar pedido",
                new List<ErrorDetail>
                {
                    new ErrorDetail { Code = "PEDIDO_500", Message = ex.Message }
                }
            ));
        }
    }
}