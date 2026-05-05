using System.Net;
using System.Net.Http.Json;
using ApiGestaoPedidos.Application.Clientes;
using ApiGestaoPedidos.Application.Pedidos;
using ApiGestaoPedidos.Application.Produtos;
using ApiGestaoPedidos.IntegrationTests.Infrastructure;
using FluentAssertions;

namespace ApiGestaoPedidos.IntegrationTests.Pedidos;

public class PedidosEndpointTests
    : IClassFixture<ApiWebApplicationFactory>
{
    private readonly HttpClient _httpClient;

    public PedidosEndpointTests(ApiWebApplicationFactory factory)
    {
        _httpClient = factory.CreateClient();
    }

    [Fact]
    public async Task CriarPedido_DeveDebitarEstoque()
    {
        var cliente = await CriarClienteAsync();
        var produto = await CriarProdutoAsync();

        var request = new CriarPedidoRequest(
            cliente.Id,
            [
                new CriarItemPedidoRequest(
                    produto.Id,
                    2)
            ]);

        var response = await _httpClient.PostAsJsonAsync(
            "/api/pedidos",
            request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var pedido = await response.Content
            .ReadFromJsonAsync<PedidoResponse>();

        pedido.Should().NotBeNull();
        pedido!.ValorTotal.Should().Be(20);
    }

    private async Task<ClienteResponse> CriarClienteAsync()
    {
        var response = await _httpClient.PostAsJsonAsync(
            "/api/clientes",
            new CriarClienteRequest(
                "Cliente Teste",
                $"{Guid.NewGuid()}@email.com",
                Guid.NewGuid().ToString()));

        return (await response.Content.ReadFromJsonAsync<ClienteResponse>())!;
    }

    private async Task<ProdutoResponse> CriarProdutoAsync()
    {
        var response = await _httpClient.PostAsJsonAsync(
            "/api/produtos",
            new CriarProdutoRequest(
                "Produto Teste",
                "Descrição",
                10,
                10));

        return (await response.Content.ReadFromJsonAsync<ProdutoResponse>())!;
    }
}