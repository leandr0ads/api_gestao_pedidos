using ApiGestaoPedidos.Application.Pedidos;
using Microsoft.AspNetCore.Mvc;
using ApiGestaoPedidos.Application.Comum;

namespace ApiGestaoPedidos.Api.Controllers;

[ApiController]
[Route("api/pedidos")]
public class PedidosController : ControllerBase
{
    private readonly PedidoServico _pedidoServico;

    public PedidosController(PedidoServico pedidoServico)
    {
        _pedidoServico = pedidoServico;
    }

    [HttpPost]
    public async Task<ActionResult<PedidoResponse>> Criar(CriarPedidoRequest request, CancellationToken cancellationToken)
    {
        var pedido = await _pedidoServico.CriarAsync(request, cancellationToken);
        return CreatedAtAction(nameof(ObterPorId), new { id = pedido.Id }, pedido);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PedidoResponse>> ObterPorId(Guid id, CancellationToken cancellationToken)
    {
        var pedido = await _pedidoServico.ObterPorIdAsync(id, cancellationToken);
        return Ok(pedido);
    }
    
    [HttpGet]
    public async Task<ActionResult<ResultadoPaginado<PedidoResponse>>> Listar([FromQuery] int pagina = 1, [FromQuery] int tamanhoPagina = 10, CancellationToken cancellationToken = default)
    {
        var resultado = await _pedidoServico.ListarAsync(pagina, tamanhoPagina, cancellationToken);
        return Ok(resultado);
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<PedidoResponse>> AtualizarStatus(Guid id, AtualizarStatusPedidoRequest request, CancellationToken cancellationToken)
    {
        var pedido = await _pedidoServico.AtualizarStatusAsync(id, request, cancellationToken);
        return Ok(pedido);
    }
}