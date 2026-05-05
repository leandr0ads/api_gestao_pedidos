using System.Net;
using System.Net.Http.Json;
using ApiGestaoPedidos.Application.Clientes;
using ApiGestaoPedidos.IntegrationTests.Infrastructure;
using FluentAssertions;

namespace ApiGestaoPedidos.IntegrationTests.Clientes;

public class ClientesEndpointTests
    : IClassFixture<ApiWebApplicationFactory>
{
    private readonly HttpClient _httpClient;

    public ClientesEndpointTests(ApiWebApplicationFactory factory)
    {
        _httpClient = factory.CreateClient();
    }

    [Fact]
    public async Task CriarCliente_DeveRetornarCreated()
    {
        var request = new CriarClienteRequest(
            "Leandro Santos",
            "leandro@email.com",
            "52998224725");

        var response = await _httpClient.PostAsJsonAsync(
            "/api/clientes",
            request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var cliente = await response.Content
            .ReadFromJsonAsync<ClienteResponse>();

        cliente.Should().NotBeNull();
        cliente!.Nome.Should().Be("Leandro Santos");
    }

    [Fact]
    public async Task CriarCliente_DeveFalhar_QuandoEmailDuplicado()
    {
        var request = new CriarClienteRequest(
            "Leandro",
            "duplicado@email.com",
            "12345678901");

        await _httpClient.PostAsJsonAsync(
            "/api/clientes",
            request);

        var response = await _httpClient.PostAsJsonAsync(
            "/api/clientes",
            request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}