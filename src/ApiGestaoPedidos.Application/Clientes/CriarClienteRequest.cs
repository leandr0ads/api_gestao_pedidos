namespace ApiGestaoPedidos.Application.Clientes;

public sealed record CriarClienteRequest(
    string Nome,
    string Email,
    string Documento);