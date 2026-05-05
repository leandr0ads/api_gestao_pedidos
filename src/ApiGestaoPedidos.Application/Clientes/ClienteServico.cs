using ApiGestaoPedidos.Application.Abstracoes;
using ApiGestaoPedidos.Domain.Clientes;
using ApiGestaoPedidos.Application.Comum;

namespace ApiGestaoPedidos.Application.Clientes;

public sealed class ClienteServico
{
    private readonly IClienteRepositorio _clienteRepositorio;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public ClienteServico(
        IClienteRepositorio clienteRepositorio,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _clienteRepositorio = clienteRepositorio;
        _unidadeDeTrabalho = unidadeDeTrabalho;
    }

    public async Task<ClienteResponse> CriarAsync(
        CriarClienteRequest request,
        CancellationToken cancellationToken = default)
    {
        var emailNormalizado = request.Email.Trim().ToLowerInvariant();
        var documentoNormalizado = request.Documento.Trim();

        if (await _clienteRepositorio.ExisteClienteAtivoComEmailAsync(emailNormalizado, cancellationToken))
            throw new RegraDeNegocioException("Já existe um cliente ativo com este e-mail.");

        if (await _clienteRepositorio.ExisteClienteAtivoComDocumentoAsync(documentoNormalizado, cancellationToken))
            throw new RegraDeNegocioException("Já existe um cliente ativo com este documento.");

        var cliente = new Cliente(
            request.Nome,
            emailNormalizado,
            documentoNormalizado);

        await _clienteRepositorio.AdicionarAsync(cliente, cancellationToken);
        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return MapearParaResponse(cliente);
    }

    public async Task<ClienteResponse> ObterPorIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var cliente = await _clienteRepositorio.ObterPorIdAsync(id, cancellationToken);

        if (cliente is null)
            throw new RecursoNaoEncontradoException("Cliente não encontrado.");

        return MapearParaResponse(cliente);
    }

    public async Task<ResultadoPaginado<ClienteResponse>> ListarAsync(
     int pagina,
     int tamanhoPagina,
     CancellationToken cancellationToken = default)
    {
        ValidarPaginacao(pagina, tamanhoPagina);

        var totalItens = await _clienteRepositorio.ContarAsync(cancellationToken);

        var clientes = await _clienteRepositorio.ListarAsync(
            pagina,
            tamanhoPagina,
            cancellationToken);

        var totalPaginas = (int)Math.Ceiling(totalItens / (double)tamanhoPagina);

        return new ResultadoPaginado<ClienteResponse>(
            clientes.Select(MapearParaResponse).ToList(),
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

    public async Task DesativarAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var cliente = await _clienteRepositorio.ObterPorIdAsync(id, cancellationToken);

        if (cliente is null)
            throw new RecursoNaoEncontradoException("Cliente não encontrado.");

        cliente.Desativar();

        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
    }

    private static ClienteResponse MapearParaResponse(Cliente cliente)
    {
        return new ClienteResponse(
            cliente.Id,
            cliente.Nome,
            cliente.Email,
            cliente.Documento,
            cliente.Ativo,
            ConversorDataHora.ConverterUtcParaSaoPaulo(cliente.DataCriacaoUtc),
            ConversorDataHora.ConverterUtcParaSaoPaulo(cliente.DataAtualizacaoUtc));
        }
}