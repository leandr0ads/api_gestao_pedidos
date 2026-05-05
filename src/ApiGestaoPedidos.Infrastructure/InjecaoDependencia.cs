using ApiGestaoPedidos.Application.Abstracoes;
using ApiGestaoPedidos.Infrastructure.Dados;
using ApiGestaoPedidos.Infrastructure.Repositorios;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ApiGestaoPedidos.Infrastructure;

public static class InjecaoDependencia
{
    public static IServiceCollection AdicionarInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<AplicacaoDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        services.AddScoped<IClienteRepositorio, ClienteRepositorio>();
        services.AddScoped<IProdutoRepositorio, ProdutoRepositorio>();
        services.AddScoped<IPedidoRepositorio, PedidoRepositorio>();
        services.AddScoped<IUnidadeDeTrabalho, UnidadeDeTrabalho>();

        return services;
    }
}