using System.Text.RegularExpressions;
using ApiGestaoPedidos.Domain.Comum;

namespace ApiGestaoPedidos.Domain.Clientes;

public class Cliente : Entidade
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public string Nome { get; private set; }
    public string Email { get; private set; }
    public string Documento { get; private set; }
    public bool Ativo { get; private set; }

    private Cliente()
    {
    }

    public Cliente(string nome, string email, string documento)
    {
        ValidarNome(nome);
        ValidarEmail(email);
        ValidarDocumento(documento);

        Nome = nome.Trim();
        Email = email.Trim().ToLowerInvariant();
        Documento = documento.Trim();
        Ativo = true;
    }

    public void Atualizar(string nome, string email)
    {
        ValidarNome(nome);
        ValidarEmail(email);

        Nome = nome.Trim();
        Email = email.Trim().ToLowerInvariant();

        DefinirDataAtualizacao();
    }

    public void Desativar()
    {
        if (!Ativo)
            return;

        Ativo = false;
        DefinirDataAtualizacao();
    }

    public void Ativar()
    {
        if (Ativo)
            return;

        Ativo = true;
        DefinirDataAtualizacao();
    }

    public void GarantirQuePodeCriarPedido()
    {
        if (!Ativo)
            throw new InvalidOperationException("Clientes inativos não podem criar pedidos.");
    }

    private static void ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome do cliente é obrigatório.", nameof(nome));
    }

    private static void ValidarEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("O e-mail do cliente é obrigatório.", nameof(email));

        if (!EmailRegex.IsMatch(email))
            throw new ArgumentException("O e-mail informado possui formato inválido.", nameof(email));
    }

    private static void ValidarDocumento(string documento)
    {
        if (string.IsNullOrWhiteSpace(documento))
            throw new ArgumentException("O documento do cliente é obrigatório.", nameof(documento));

        if (!ValidadorDocumento.DocumentoValido(documento))
            throw new ArgumentException("O documento informado é inválido.", nameof(documento));
    }
}