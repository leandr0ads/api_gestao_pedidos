using ApiGestaoPedidos.Application.Abstracoes;
using ApiGestaoPedidos.Application.Comum;
using ApiGestaoPedidos.Domain.Clientes;
using ApiGestaoPedidos.Domain.Pedidos;

namespace ApiGestaoPedidos.Application.Pedidos;

public sealed class PedidoServico
{
    private readonly IClienteRepositorio _clienteRepositorio;
    private readonly IProdutoRepositorio _produtoRepositorio;
    private readonly IPedidoRepositorio _pedidoRepositorio;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public PedidoServico(
        IClienteRepositorio clienteRepositorio,
        IProdutoRepositorio produtoRepositorio,
        IPedidoRepositorio pedidoRepositorio,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _clienteRepositorio = clienteRepositorio;
        _produtoRepositorio = produtoRepositorio;
        _pedidoRepositorio = pedidoRepositorio;
        _unidadeDeTrabalho = unidadeDeTrabalho;
    }

    public async Task<PedidoResponse> CriarAsync(
    CriarPedidoRequest request,
    CancellationToken cancellationToken = default)
    {
        return await _unidadeDeTrabalho.ExecutarEmTransacaoAsync(async () =>
        {
            if (request.Itens is null || request.Itens.Count == 0)
                throw new RegraDeNegocioException("O pedido deve possuir ao menos um item.");

            var cliente = await _clienteRepositorio.ObterPorIdAsync(
                request.ClienteId,
                cancellationToken);

            if (cliente is null)
                throw new RecursoNaoEncontradoException("Cliente não encontrado.");

            cliente.GarantirQuePodeCriarPedido();

            var produtoIds = request.Itens
                .Select(item => item.ProdutoId)
                .Distinct()
                .ToList();

            var produtos = await _produtoRepositorio.ObterPorIdsAsync(
                produtoIds,
                cancellationToken);

            if (produtos.Count != produtoIds.Count)
                throw new RecursoNaoEncontradoException("Um ou mais produtos informados não foram encontrados.");

            var itensPedido = new List<ItemPedido>();

            foreach (var itemRequest in request.Itens)
            {
                if (itemRequest.Quantidade <= 0)
                    throw new InvalidOperationException("A quantidade do item deve ser maior que zero.");

                var produto = produtos.First(produto => produto.Id == itemRequest.ProdutoId);

                produto.GarantirQuePodeSerAdicionadoAoPedido();
                produto.DebitarEstoque(itemRequest.Quantidade);

                var itemPedido = new ItemPedido(
                    produto.Id,
                    itemRequest.Quantidade,
                    produto.Preco);

                itensPedido.Add(itemPedido);
            }

            var pedido = new Pedido(cliente.Id, itensPedido);

            await _pedidoRepositorio.AdicionarAsync(pedido, cancellationToken);

            return MapearParaResponse(pedido);

        }, cancellationToken);
    }

    public async Task<ResultadoPaginado<PedidoResponse>> ListarAsync(int pagina, int tamanhoPagina, CancellationToken cancellationToken = default)
    {
        ValidarPaginacao(pagina, tamanhoPagina);

        var totalItens = await _pedidoRepositorio.ContarAsync(cancellationToken);

        var pedidos = await _pedidoRepositorio.ListarAsync(
            pagina,
            tamanhoPagina,
            cancellationToken);

        var totalPaginas = (int)Math.Ceiling(totalItens / (double)tamanhoPagina);

        return new ResultadoPaginado<PedidoResponse>(
            pedidos.Select(MapearParaResponse).ToList(),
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

    public async Task<PedidoResponse> AtualizarStatusAsync(
    Guid id,
    AtualizarStatusPedidoRequest request,
    CancellationToken cancellationToken = default)
    {
        return await _unidadeDeTrabalho.ExecutarEmTransacaoAsync(async () =>
        {
            var pedido = await ObterPedidoObrigatorioAsync(id, cancellationToken);

            if (request.Status == StatusPedido.Pago)
            {
                pedido.MarcarComoPago(request.Motivo);
            }
            else if (request.Status == StatusPedido.Enviado)
            {
                pedido.MarcarComoEnviado(request.Motivo);
            }
            else if (request.Status == StatusPedido.Cancelado)
            {
                pedido.Cancelar(request.Motivo);

                var produtoIds = pedido.Itens
                    .Select(item => item.ProdutoId)
                    .Distinct()
                    .ToList();

                var produtos = await _produtoRepositorio.ObterPorIdsAsync(
                    produtoIds,
                    cancellationToken);

                foreach (var item in pedido.Itens)
                {
                    var produto = produtos.First(produto => produto.Id == item.ProdutoId);
                    produto.RetornarEstoque(item.Quantidade);
                }
            }
            else
            {
                throw new RegraDeNegocioException("Status informado inválido para alteração.");
            }

            return MapearParaResponse(pedido);

        }, cancellationToken);
    }

    private async Task<Pedido> ObterPedidoObrigatorioAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var pedido = await _pedidoRepositorio.ObterPorIdAsync(id, cancellationToken);

        if (pedido is null)
            throw new RecursoNaoEncontradoException("Pedido não encontrado.");

        return pedido;
    }

    private static PedidoResponse MapearParaResponse(Pedido pedido)
    {
        var itens = pedido.Itens
            .Select(item => new ItemPedidoResponse(
                item.Id,
                item.ProdutoId,
                item.Quantidade,
                item.PrecoUnitario,
                item.ValorTotal))
            .ToList();

        var historico = pedido.HistoricoStatus
            .OrderBy(h => h.DataAlteracaoUtc)
            .Select(h => new HistoricoStatusPedidoResponse(
                h.Id,
                h.StatusAnterior,
                h.NovoStatus,
                h.DataAlteracaoUtc,
                h.Motivo))
            .ToList();

        return new PedidoResponse(
            pedido.Id,
            pedido.ClienteId,
            pedido.Status,
            pedido.ValorTotal,
            ConversorDataHora.ConverterUtcParaSaoPaulo(pedido.DataCriacaoUtc),
            ConversorDataHora.ConverterUtcParaSaoPaulo(pedido.DataAtualizacaoUtc),
            itens,
            historico);
    }
    public async Task<PedidoResponse> ObterPorIdAsync(
    Guid id,
    CancellationToken cancellationToken = default)
    {
        var pedido = await ObterPedidoObrigatorioAsync(
            id,
            cancellationToken);

        return MapearParaResponse(pedido);
    }
}