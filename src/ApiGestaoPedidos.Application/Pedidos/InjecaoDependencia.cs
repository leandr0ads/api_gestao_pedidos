using ApiGestaoPedidos.Application.Clientes;
using ApiGestaoPedidos.Application.Pedidos;
using ApiGestaoPedidos.Application.Produtos;
using Microsoft.Extensions.DependencyInjection;

namespace ApiGestaoPedidos.Application;

public static class InjecaoDependencia
{
    public static IServiceCollection AdicionarApplication(this IServiceCollection services)
    {
        services.AddScoped<ClienteServico>();
        services.AddScoped<ProdutoServico>();
        services.AddScoped<PedidoServico>();

        return services;
    }
}