using ApiGestaoPedidos.Application.Clientes;
using Microsoft.AspNetCore.Mvc;
using ApiGestaoPedidos.Application.Comum;

namespace ApiGestaoPedidos.Api.Controllers;

[ApiController]
[Route("api/clientes")]
public class ClientesController : ControllerBase
{
    private readonly ClienteServico _clienteServico;

    public ClientesController(ClienteServico clienteServico)
    {
        _clienteServico = clienteServico;
    }

    [HttpPost]
    public async Task<ActionResult<ClienteResponse>> Criar(CriarClienteRequest request, CancellationToken cancellationToken)
    {
        var cliente = await _clienteServico.CriarAsync(request, cancellationToken);
        return CreatedAtAction(nameof(ObterPorId), new { id = cliente.Id }, cliente);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ClienteResponse>> ObterPorId(Guid id, CancellationToken cancellationToken)
    {
        var cliente = await _clienteServico.ObterPorIdAsync(id, cancellationToken);
        return Ok(cliente);
    }

    [HttpGet]
    public async Task<ActionResult<ResultadoPaginado<ClienteResponse>>> Listar([FromQuery] int pagina = 1, [FromQuery] int tamanhoPagina = 10, CancellationToken cancellationToken = default)
    {
        var resultado = await _clienteServico.ListarAsync(pagina, tamanhoPagina, cancellationToken);
        return Ok(resultado);
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> Desativar(Guid id, CancellationToken cancellationToken)
    {
        await _clienteServico.DesativarAsync(id, cancellationToken);
        return NoContent();
    }
}