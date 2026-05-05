using ApiGestaoPedidos.Domain.Pedidos;
using FluentAssertions;

namespace ApiGestaoPedidos.UnitTests.Pedidos;

public class PedidoTests
{
    [Fact]
    public void CriarPedido_DeveIniciarComStatusCriado()
    {
        var item = new ItemPedido(Guid.NewGuid(), 2, 10);

        var pedido = new Pedido(Guid.NewGuid(), new[] { item });

        pedido.Status.Should().Be(StatusPedido.Criado);
    }

    [Fact]
    public void CriarPedido_DeveCalcularValorTotal()
    {
        var item1 = new ItemPedido(Guid.NewGuid(), 2, 10);
        var item2 = new ItemPedido(Guid.NewGuid(), 3, 5);

        var pedido = new Pedido(Guid.NewGuid(), new[] { item1, item2 });

        pedido.ValorTotal.Should().Be(35);
    }

    [Fact]
    public void CriarPedido_DeveGerarHistoricoInicial()
    {
        var item = new ItemPedido(Guid.NewGuid(), 1, 10);

        var pedido = new Pedido(Guid.NewGuid(), new[] { item });

        pedido.HistoricoStatus.Should().HaveCount(1);
        pedido.HistoricoStatus.First().NovoStatus.Should().Be(StatusPedido.Criado);
    }

    [Fact]
    public void MarcarComoPago_DeveAlterarStatus_DeCriadoParaPago()
    {
        var pedido = CriarPedido();

        pedido.MarcarComoPago("Pagamento aprovado");

        pedido.Status.Should().Be(StatusPedido.Pago);
    }

    [Fact]
    public void MarcarComoEnviado_DeveAlterarStatus_DePagoParaEnviado()
    {
        var pedido = CriarPedido();

        pedido.MarcarComoPago();
        pedido.MarcarComoEnviado();

        pedido.Status.Should().Be(StatusPedido.Enviado);
    }

    [Fact]
    public void Cancelar_DeveAlterarStatus_DeCriadoParaCancelado()
    {
        var pedido = CriarPedido();

        pedido.Cancelar("Cliente desistiu");

        pedido.Status.Should().Be(StatusPedido.Cancelado);
    }

    [Fact]
    public void Cancelar_DeveFalhar_QuandoPedidoJaFoiEnviado()
    {
        var pedido = CriarPedido();
        pedido.MarcarComoPago();
        pedido.MarcarComoEnviado();

        Action act = () => pedido.Cancelar();

        act.Should()
            .Throw<InvalidOperationException>()
            .WithMessage("Um pedido enviado não pode ter seu status alterado.");
    }

    [Fact]
    public void MarcarComoPago_DeveFalhar_QuandoPedidoCancelado()
    {
        var pedido = CriarPedido();
        pedido.Cancelar();

        Action act = () => pedido.MarcarComoPago();

        act.Should()
            .Throw<InvalidOperationException>()
            .WithMessage("Um pedido cancelado não pode ter seu status alterado.");
    }

    [Fact]
    public void MarcarComoEnviado_DeveFalhar_QuandoPedidoAindaEstaCriado()
    {
        var pedido = CriarPedido();

        Action act = () => pedido.MarcarComoEnviado();

        act.Should()
            .Throw<InvalidOperationException>()
            .WithMessage("Transição de status inválida:*");
    }

    private static Pedido CriarPedido()
    {
        var item = new ItemPedido(Guid.NewGuid(), 1, 10);
        return new Pedido(Guid.NewGuid(), new[] { item });
    }
}