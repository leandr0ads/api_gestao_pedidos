namespace ApiGestaoPedidos.Application.Comum;

public class RegraDeNegocioException : Exception
{
    public RegraDeNegocioException(string mensagem)
        : base(mensagem)
    {
    }
}