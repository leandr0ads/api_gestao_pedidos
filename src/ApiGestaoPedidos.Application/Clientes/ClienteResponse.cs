namespace ApiGestaoPedidos.Application.Clientes;

public sealed record ClienteResponse(
    Guid Id,
    string Nome,
    string Email,
    string Documento,
    bool Ativo,
    DateTime DataCriacaoUtc,
    DateTime? DataAtualizacaoUtc);