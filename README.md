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

A solução foi implementada como um monólito modular organizado em camadas, inspirado em Arquitetura Limpa.

Optei por evitar microsserviços neste desafio, pois o domínio possui forte necessidade de consistência transacional entre pedido e estoque. Separar prematuramente em serviços distribuídos adicionaria complexidade com mensageria, consistência eventual, retries, idempotência e observabilidade distribuída.

Camadas
Domain

Contém as entidades e regras centrais de negócio:

Cliente
Produto
Pedido
ItemPedido
HistoricoStatusPedido

As regras intrínsecas das entidades ficam protegidas no domínio.

Application

Orquestra os casos de uso e define os contratos de repositórios.

Infrastructure

Implementa persistência com Entity Framework Core, SQL Server, mapeamentos, repositórios e unidade de trabalho.

API

Expõe os endpoints REST, configura Swagger/OpenAPI e centraliza o tratamento de erros via middleware.

Endpoints
Clientes
POST /api/clientes
GET /api/clientes
GET /api/clientes/{id}
PATCH /api/clientes/{id}/status
Produtos
POST /api/produtos
GET /api/produtos
GET /api/produtos/{id}
PUT /api/produtos/{id}
PATCH /api/produtos/{id}/status
PATCH /api/produtos/{id}/estoque
PATCH /api/produtos/{id}/preco
Pedidos
POST /api/pedidos
GET /api/pedidos
GET /api/pedidos/{id}
PATCH /api/pedidos/{id}/status
Paginação

Os endpoints de listagem suportam paginação via query string.

Exemplo:

GET /api/clientes?pagina=1&tamanhoPagina=10

Formato da resposta:

{
  "itens": [],
  "pagina": 1,
  "tamanhoPagina": 10,
  "totalItens": 0,
  "totalPaginas": 0
}

O tamanho máximo de página adotado é 100 registros.

Validações

As validações foram distribuídas conforme responsabilidade:

regras da entidade ficam no domínio;
regras que dependem de consulta ao banco ficam na camada Application;
violações são convertidas em respostas HTTP pelo middleware da API.

Exemplos de validações implementadas:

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
Valores monetários

Os valores monetários foram modelados com decimal.

Essa escolha evita problemas comuns de precisão binária existentes em double e float, sendo mais adequada para valores financeiros.

No banco de dados, os campos monetários são configurados com precisão decimal(18,2).

A API não aceita o valor total do pedido nem o preço unitário do item como fonte confiável enviada pelo cliente. Esses valores são calculados pela aplicação a partir dos dados persistidos.

Datas e fuso horário

As datas são persistidas em UTC no banco de dados.

Nos responses da API, as datas são convertidas para o fuso America/Sao_Paulo.

Essa decisão mantém consistência na persistência e apresenta as informações no fuso esperado pelo contexto do desafio.

Estratégia de estoque

O estoque representa a quantidade disponível de cada produto para novos pedidos.

Ao criar um pedido:

o cliente é validado;
os produtos são carregados;
o produto ativo é validado;
o estoque suficiente é validado;
o item do pedido é criado com o preço atual do produto;
o estoque é debitado;
o pedido é salvo.

A operação ocorre dentro de uma transação. Se qualquer item for inválido, o pedido não é criado e nenhum estoque é debitado parcialmente.

Concorrência de estoque

A solução utiliza transação para garantir consistência dentro de uma requisição.

Em um cenário real com múltiplas requisições simultâneas disputando o mesmo estoque, a evolução recomendada seria adicionar controle de concorrência otimista com RowVersion no produto.

Dessa forma, se duas requisições tentarem alterar o mesmo estoque simultaneamente, uma delas poderia falhar com conflito de concorrência, permitindo tratamento com retry controlado ou retorno 409 Conflict.

Histórico de status

Toda transição válida de status gera histórico.

A criação do pedido também gera um registro inicial com status Criado.

Transições inválidas não geram histórico.

Caso o status enviado seja igual ao status atual, a API retorna erro de regra de negócio.

Testes

Foram implementados testes unitários e testes de integração.

Testes unitários

Validam regras puras de domínio, como:

criação de produto;
estoque negativo;
débito de estoque;
criação de pedido;
cálculo de total;
transições de status.
Testes de integração

Validam o fluxo completo:

HTTP -> Controller -> Application -> Infrastructure -> Banco

Foi utilizado SQLite InMemory para facilitar a execução local e evitar dependência de banco externo durante os testes.

Como executar

Restaurar pacotes:

dotnet restore

Aplicar migrations:

dotnet ef database update --project src/ApiGestaoPedidos.Infrastructure --startup-project src/ApiGestaoPedidos.Api --context AplicacaoDbContext

Executar API:

dotnet run --project src/ApiGestaoPedidos.Api

Executar testes:

dotnet test
Pontos fora do escopo e evolução futura

Caso a solução evoluísse para um cenário real de produção, com maior volume de dados, múltiplos times e necessidade de escalabilidade horizontal, a próxima evolução natural seria a decomposição do monólito modular em microsserviços orientados por domínio.

Uma possível divisão seria:

Serviço de Clientes: responsável pelo ciclo de vida de clientes;
Serviço de Catálogo/Produtos: responsável por produtos, preços e estoque;
Serviço de Pedidos: responsável pela criação e fluxo de status dos pedidos;
Serviço de Auditoria/Histórico: responsável pelo armazenamento e consulta de eventos históricos.

A comunicação entre serviços poderia ser realizada de forma assíncrona utilizando RabbitMQ, através de eventos de domínio como:

PedidoCriado;
PedidoPago;
PedidoCancelado;
EstoqueDebitado;
ProdutoAtualizado.

Essa abordagem permitiria escalabilidade independente por domínio, menor acoplamento entre contextos, processamento assíncrono de eventos e maior resiliência operacional.

Em resumo, para este desafio optei por um monólito modular porque ele atende melhor à necessidade de consistência transacional entre pedido e estoque. Com crescimento de escala ou múltiplos times, a evolução natural seria quebrar por bounded contexts e integrar os serviços via mensageria.


Depois rode:

```bash
git add README.md
git commit -m "docs: standardize project documentation"