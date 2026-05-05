using ApiGestaoPedidos.Application.Produtos;
using Microsoft.AspNetCore.Mvc;
using ApiGestaoPedidos.Application.Comum;


namespace ApiGestaoPedidos.Api.Controllers;

[ApiController]
[Route("api/produtos")]
public class ProdutosController : ControllerBase
{
    private readonly ProdutoServico _produtoServico;

    public ProdutosController(ProdutoServico produtoServico)
    {
        _produtoServico = produtoServico;
    }

    [HttpPost]
    public async Task<ActionResult<ProdutoResponse>> Criar(CriarProdutoRequest request, CancellationToken cancellationToken)
    {
        var produto = await _produtoServico.CriarAsync(request, cancellationToken);
        return CreatedAtAction(nameof(ObterPorId), new { id = produto.Id }, produto);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProdutoResponse>> ObterPorId(
        Guid id,
        CancellationToken cancellationToken)
    {
        var produto = await _produtoServico.ObterPorIdAsync(id, cancellationToken);
        return Ok(produto);
    }

    [HttpGet]
    public async Task<ActionResult<ResultadoPaginado<ProdutoResponse>>> Listar([FromQuery] int pagina = 1, [FromQuery] int tamanhoPagina = 10, CancellationToken cancellationToken = default)
    {
        var resultado = await _produtoServico.ListarAsync(pagina, tamanhoPagina, cancellationToken);
        return Ok(resultado);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProdutoResponse>> Atualizar(Guid id, AtualizarProdutoRequest request, CancellationToken cancellationToken)
    {
        var produto = await _produtoServico.AtualizarAsync(id, request, cancellationToken);
        return Ok(produto);
    }

    [HttpPatch("{id:guid}/preco")]
    public async Task<ActionResult<ProdutoResponse>> AtualizarPreco(Guid id, AtualizarPrecoProdutoRequest request, CancellationToken cancellationToken)
    {
        var produto = await _produtoServico.AtualizarPrecoAsync(id, request, cancellationToken);
        return Ok(produto);
    }

    [HttpPatch("{id:guid}/estoque")]
    public async Task<ActionResult<ProdutoResponse>> AtualizarEstoque(Guid id, AtualizarEstoqueProdutoRequest request, CancellationToken cancellationToken)
    {
        var produto = await _produtoServico.AtualizarEstoqueAsync(id, request, cancellationToken);
        return Ok(produto);
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<ProdutoResponse>> AtualizarStatus(Guid id, AtualizarStatusProdutoRequest request, CancellationToken cancellationToken)
    {
        var produto = await _produtoServico.AtualizarStatusAsync(id, request, cancellationToken);
        return Ok(produto);
    }
}