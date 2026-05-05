using ApiGestaoPedidos.Application.Abstracoes;
using ApiGestaoPedidos.Application.Comum;
using ApiGestaoPedidos.Domain.Pedidos;
using ApiGestaoPedidos.Domain.Produtos;

namespace ApiGestaoPedidos.Application.Produtos;

public sealed class ProdutoServico
{
    private readonly IProdutoRepositorio _produtoRepositorio;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public ProdutoServico(
        IProdutoRepositorio produtoRepositorio,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _produtoRepositorio = produtoRepositorio;
        _unidadeDeTrabalho = unidadeDeTrabalho;
    }

    public async Task<ProdutoResponse> CriarAsync(
        CriarProdutoRequest request,
        CancellationToken cancellationToken = default)
    {
        var produto = new Produto(
            request.Nome,
            request.Descricao,
            request.Preco,
            request.QuantidadeEstoque);

        await _produtoRepositorio.AdicionarAsync(produto, cancellationToken);
        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return MapearParaResponse(produto);
    }

    public async Task<ProdutoResponse> ObterPorIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var produto = await ObterProdutoObrigatorioAsync(id, cancellationToken);

        return MapearParaResponse(produto);
    }

    public async Task<ResultadoPaginado<ProdutoResponse>> ListarAsync(
    int pagina,
    int tamanhoPagina,
    CancellationToken cancellationToken = default)
    {
        ValidarPaginacao(pagina, tamanhoPagina);

        var totalItens = await _produtoRepositorio.ContarAsync(cancellationToken);

        var produtos = await _produtoRepositorio.ListarAsync(
            pagina,
            tamanhoPagina,
            cancellationToken);

        var totalPaginas = (int)Math.Ceiling(totalItens / (double)tamanhoPagina);

        return new ResultadoPaginado<ProdutoResponse>(
            produtos.Select(MapearParaResponse).ToList(),
            pagina,
            tamanhoPagina,
            totalItens,
            totalPaginas);
    }

    private static void ValidarPaginacao(int pagina, int tamanhoPagina)
    {
        if (pagina <= 0)
            throw new ArgumentException("A página deve ser maior que zero.", nameof(pagina));

        if (tamanhoPagina <= 0 || tamanhoPagina > 100)
            throw new ArgumentException("O tamanho da página deve estar entre 1 e 100.", nameof(tamanhoPagina));
    }

    public async Task<ProdutoResponse> AtualizarAsync(
        Guid id,
        AtualizarProdutoRequest request,
        CancellationToken cancellationToken = default)
    {
        var produto = await ObterProdutoObrigatorioAsync(id, cancellationToken);

        produto.Atualizar(request.Nome, request.Descricao);

        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return MapearParaResponse(produto);
    }

    public async Task<ProdutoResponse> AtualizarPrecoAsync(
        Guid id,
        AtualizarPrecoProdutoRequest request,
        CancellationToken cancellationToken = default)
    {
        var produto = await ObterProdutoObrigatorioAsync(id, cancellationToken);

        produto.AtualizarPreco(request.Preco);

        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return MapearParaResponse(produto);
    }

    public async Task<ProdutoResponse> AtualizarEstoqueAsync(
        Guid id,
        AtualizarEstoqueProdutoRequest request,
        CancellationToken cancellationToken = default)
    {
        var produto = await ObterProdutoObrigatorioAsync(id, cancellationToken);

        produto.AtualizarEstoque(request.QuantidadeEstoque);

        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return MapearParaResponse(produto);
    }

    public async Task<ProdutoResponse> AtualizarStatusAsync(
        Guid id,
        AtualizarStatusProdutoRequest request,
        CancellationToken cancellationToken = default)
    {
        var produto = await ObterProdutoObrigatorioAsync(id, cancellationToken);

        if (request.Ativo)
            produto.Ativar();
        else
            produto.Desativar();

        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return MapearParaResponse(produto);
    }

    private async Task<Produto> ObterProdutoObrigatorioAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var produto = await _produtoRepositorio.ObterPorIdAsync(id, cancellationToken);

        if (produto is null)
            throw new RecursoNaoEncontradoException("Produto não encontrado.");

        return produto;
    }

    private static ProdutoResponse MapearParaResponse(Produto produto)
    {
        return new ProdutoResponse(
            produto.Id,
            produto.Nome,
            produto.Descricao,
            produto.Preco,
            produto.QuantidadeEstoque,
            produto.Ativo,
            ConversorDataHora.ConverterUtcParaSaoPaulo(produto.DataCriacaoUtc),
            ConversorDataHora.ConverterUtcParaSaoPaulo(produto.DataAtualizacaoUtc));
    }
}