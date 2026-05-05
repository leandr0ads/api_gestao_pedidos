# API Gestão de Pedidos

API REST desenvolvida em .NET 8 para gerenciamento de clientes, produtos, estoque e pedidos.

## Tecnologias utilizadas

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Swagger/OpenAPI
- xUnit
- SQLite InMemory para testes de integração

## Estrutura da solução

```text
src/
  ApiGestaoPedidos.Api
  ApiGestaoPedidos.Application
  ApiGestaoPedidos.Domain
  ApiGestaoPedidos.Infrastructure

tests/
  ApiGestaoPedidos.UnitTests
  ApiGestaoPedidos.IntegrationTests

Decisão arquitetural

A solução foi implementada como um monólito modular organizado em camadas, inspirado em Arquitetura Limpa. Evitei complexidade desnecessária de microsserviços, já que o desafio possui forte necessidade de consistência transacional 
entre pedido e estoque.

Camadas
Domain: contém as entidades e regras centrais de negócio: Cliente, Produto, Pedido, ItemPedido, HistoricoStatusPedido.
Application: orquestra os casos de uso e define contratos de repositórios.
Infrastructure: implementa persistência com Entity Framework Core e SQL Server
API: endpoints REST, Swagger e middleware de tratamento de erros.

Endpoints esperados:

Clientes:
POST /api/clientes
GET /api/clientes
GET /api/clientes/{id}
PATCH /api/clientes/{id}/status
Produtos:
POST /api/produtos
GET /api/produtos
GET /api/produtos/{id}
PUT /api/produtos/{id}
PATCH /api/produtos/{id}/status
PATCH /api/produtos/{id}/estoque
PATCH /api/produtos/{id}/preco
Pedidos:
POST /api/pedidos
GET /api/pedidos
GET /api/pedidos/{id}
PATCH /api/pedidos/{id}/status
Paginação:
GET /api/clientes?pagina=1&tamanhoPagina=10


.

Validações: as validações foram distribuídas conforme responsabilidade: regras da entidade ficam no domínio e regras que dependem de consulta ao banco ficam na application, já as violações são convertidas em respostas HTTP pelo middleware.

Exemplos:
e-mail obrigatório e com formato válido;
CPF/CNPJ validado algoritmicamente quando possuir 11 ou 14 dígitos;
produto não pode ter preço menor ou igual a zero;
estoque não pode ser negativo;
pedido deve possuir ao menos um item;
cliente inativo não pode criar pedido;
produto inativo não pode ser adicionado ao pedido.

Códigos HTTP
201 Created para criação de recursos;
200 OK para consultas e alterações com retorno;
204 No Content para operações sem corpo de resposta;
400 Bad Request para validações e regras de negócio;
404 Not Found para recursos inexistentes;
500 Internal Server Error para erros inesperados.


Valores monetários: valores monetários foram modelados com decimal, decimal evita problemas comuns de double/float e é mais adequado para valores financeiros. No banco, os campos são configurados com precisão decimal(18,2).

As datas são persistidas em UTC no banco de dados.

Nos responses da API, as datas são convertidas para o fuso America/Sao_Paulo.


Estratégia de estoque: o estoque representa a quantidade disponível para novos pedidos.

Ao criar um pedido:
1. cliente é validado;
2. produtos são carregados;
3. produto ativo é validado;
4. estoque suficiente é validado;
5. item do pedido é criado com o preço atual do produto;
6. estoque é debitado;
7. pedido é salvo.

A operação ocorre dentro de uma transação. Se qualquer item for inválido, o pedido não é criado e nenhum estoque é debitado parcialmente.



Histórico de status: toda transição válida de status gera histórico e a criação do pedido também gera um registro inicial com status Criado.
Transições inválidas não geram histórico.
Caso o status enviado seja igual ao status atual, a API retorna erro de regra de negócio.

Testes
Foram implementados testes unitários e testes de integração.

Testes unitários: validam regras puras de domínio, como:
criação de produto;
estoque negativo;
débito de estoque;
criação de pedido;
cálculo de total;
transições de status.
Testes de integração

Validam o fluxo completo: HTTP -> Controller -> Application -> Infrastructure -> Banco
Foi utilizado SQLite InMemory para facilitar execução local e evitar dependência de banco externo nos testes.

Como executar
Restaurar pacotes:
dotnet restore

Subir banco:
dotnet ef database update --project src/ApiGestaoPedidos.Infrastructure --startup-project src/ApiGestaoPedidos.Api --context AplicacaoDbContext

Executar API:
dotnet run --project src/ApiGestaoPedidos.Api

Executar testes:
dotnet test


**Pontos fora do escopo**

Caso a solução evoluísse para um cenário real de produção, com maior volume de dados, múltiplos times e necessidade de escalabilidade horizontal, a próxima evolução natural seria a decomposição do monólito modular em
microsserviços orientados por domínio.

Serviço de Clientes: responsável pelo ciclo de vida de clientes;
Serviço de Catálogo/Produtos: responsável por produtos, preços e estoque;
Serviço de Pedidos: responsável pela criação e fluxo de status dos pedidos;
Serviço de Auditoria/Histórico: responsável pelo armazenamento e consulta de eventos históricos.

A comunicação entre serviços poderia ser realizada de forma assíncrona utilizando RabbitMQ, através de eventos de domínio como: PedidoCriado, PedidoPago, PedidoCancelado, EstoqueDebitado, ProdutoAtualizado

Essa abordagem permitiria: escalabilidade independente por domínio, menor acoplamento entre contextos, processamento assíncrono de eventos, maior resiliência operacional.

Resumindo: desafio exige consistência transacional entre pedido e estoque. Em um primeiro momento, optei por um monólito modular com separação clara de responsabilidades, reduzindo complexidade distribuída. 
Com crescimento de escala ou múltiplos times, a evolução natural seria quebrar por bounded contexts e integrar via RabbitMQ.


Depois disso rode:

```bash
dotnet build
dotnet test