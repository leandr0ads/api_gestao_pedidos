# API Gestão de Pedidos

API REST desenvolvida em .NET 8 para gerenciamento de clientes, produtos, estoque e pedidos.

---

## Tecnologias

| Tecnologia | Uso |
|---|---|
| .NET 8 | Runtime e SDK |
| ASP.NET Core Web API | Framework HTTP |
| Entity Framework Core | ORM e migrações |
| SQL Server | Banco de dados principal |
| SQLite InMemory | Banco de dados para testes |
| Swagger / OpenAPI | Documentação da API |
| xUnit | Testes unitários e de integração |

---

## Estrutura da solução
src/
ApiGestaoPedidos.Api             # Camada de apresentação (controllers, middleware, Swagger)
ApiGestaoPedidos.Application     # Casos de uso e contratos de repositórios
ApiGestaoPedidos.Domain          # Entidades e regras de negócio
ApiGestaoPedidos.Infrastructure  # Persistência, EF Core, repositórios e UoW
tests/
ApiGestaoPedidos.UnitTests        # Testes de domínio e regras puras
ApiGestaoPedidos.IntegrationTests # Testes de fluxo completo (HTTP → DB)

---

## Decisão arquitetural

A solução foi implementada como um **monólito modular em camadas**, inspirado em Clean Architecture.

Microsserviços foram descartados neste estágio porque o domínio possui forte necessidade de **consistência transacional entre pedido e estoque**. Separar prematuramente em serviços distribuídos adicionaria complexidade desnecessária: mensageria, consistência eventual, retries, idempotência e observabilidade distribuída.

### Camadas

| Camada | Responsabilidade |
|---|---|
| **Domain** | Entidades (`Cliente`, `Produto`, `Pedido`, `ItemPedido`, `HistoricoStatusPedido`) e regras intrínsecas de negócio |
| **Application** | Orquestração dos casos de uso e contratos de repositórios |
| **Infrastructure** | Persistência com EF Core, mapeamentos, repositórios e Unit of Work |
| **API** | Endpoints REST, configuração do Swagger e middleware centralizado de erros |

---

## Endpoints

### Clientes

| Método | Rota | Descrição |
|---|---|---|
| `POST` | `/api/clientes` | Criar cliente |
| `GET` | `/api/clientes` | Listar clientes (paginado) |
| `GET` | `/api/clientes/{id}` | Buscar cliente por ID |
| `PATCH` | `/api/clientes/{id}/status` | Atualizar status do cliente |

### Produtos

| Método | Rota | Descrição |
|---|---|---|
| `POST` | `/api/produtos` | Criar produto |
| `GET` | `/api/produtos` | Listar produtos (paginado) |
| `GET` | `/api/produtos/{id}` | Buscar produto por ID |
| `PUT` | `/api/produtos/{id}` | Atualizar produto |
| `PATCH` | `/api/produtos/{id}/status` | Atualizar status |
| `PATCH` | `/api/produtos/{id}/estoque` | Atualizar estoque |
| `PATCH` | `/api/produtos/{id}/preco` | Atualizar preço |

### Pedidos

| Método | Rota | Descrição |
|---|---|---|
| `POST` | `/api/pedidos` | Criar pedido |
| `GET` | `/api/pedidos` | Listar pedidos (paginado) |
| `GET` | `/api/pedidos/{id}` | Buscar pedido por ID |
| `PATCH` | `/api/pedidos/{id}/status` | Atualizar status do pedido |

---

## Paginação

Todos os endpoints de listagem suportam paginação via query string:
GET /api/clientes?pagina=1&tamanhoPagina=10

Formato da resposta:

```json
{
  "itens": [],
  "pagina": 1,
  "tamanhoPagina": 10,
  "totalItens": 0,
  "totalPaginas": 0
}
```

> O tamanho máximo de página é **100 registros**.

---

## Validações

As validações são distribuídas conforme a responsabilidade de cada camada:

- **Domain** — regras intrínsecas da entidade
- **Application** — regras que dependem de consulta ao banco
- **API** — conversão de violações em respostas HTTP via middleware

Exemplos de validações implementadas:

- E-mail obrigatório e com formato válido
- CPF/CNPJ validado algoritmicamente (11 ou 14 dígitos)
- Preço do produto deve ser maior que zero
- Estoque não pode ser negativo
- Pedido deve possuir ao menos um item
- Cliente inativo não pode criar pedido
- Produto inativo não pode ser adicionado ao pedido

---

## Códigos HTTP

| Código | Situação |
|---|---|
| `201 Created` | Criação de recursos |
| `200 OK` | Consultas e alterações com retorno |
| `204 No Content` | Operações sem corpo de resposta |
| `400 Bad Request` | Validações e regras de negócio |
| `404 Not Found` | Recursos inexistentes |
| `500 Internal Server Error` | Erros inesperados |

---

## 💰 Modelagem de dados

### Valores monetários

Os valores monetários são modelados com `decimal`, evitando problemas de precisão binária de `double` e `float`. No banco de dados, os campos são configurados com `decimal(18,2)`.

O valor total do pedido e o preço unitário do item **não são aceitos como entrada do cliente** — ambos são calculados pela aplicação a partir dos dados persistidos.

### Datas e fuso horário

- As datas são persistidas em **UTC** no banco de dados.
- Nos responses, as datas são convertidas para o fuso **America/Sao_Paulo**.

---

## Estratégia de estoque

O estoque representa a quantidade disponível de cada produto para novos pedidos.

Ao criar um pedido, a seguinte sequência ocorre dentro de uma **transação**:

1. Validação do cliente
2. Carregamento e validação dos produtos (ativo e com estoque suficiente)
3. Criação dos itens do pedido com o **preço atual do produto**
4. Débito do estoque
5. Persistência do pedido

Se qualquer etapa falhar, o pedido não é criado e **nenhum estoque é debitado parcialmente**.

### Concorrência de estoque

A transação garante consistência dentro de uma única requisição. Para cenários com múltiplas requisições simultâneas, a evolução recomendada é adicionar **controle de concorrência otimista** com `RowVersion` no produto, retornando `409 Conflict` em caso de conflito e permitindo retry controlado.

---

## Histórico de status

- Toda transição válida de status gera um registro histórico.
- A criação do pedido gera automaticamente um registro com status `Criado`.
- Transições inválidas não geram histórico.
- Enviar o mesmo status atual retorna erro de regra de negócio.

---

## Testes

### Testes unitários

Validam regras puras de domínio:

- Criação de produto e cliente
- Estoque negativo e débito de estoque
- Criação de pedido e cálculo de total
- Transições de status

### Testes de integração

Validam o fluxo completo: `HTTP → Controller → Application → Infrastructure → Banco`

Utilizam **SQLite InMemory** para execução local sem dependência de banco externo.

---

## Como executar

**1. Restaurar pacotes**

```bash
dotnet restore
```

**2. Aplicar migrations**

```bash
dotnet ef database update \
  --project src/ApiGestaoPedidos.Infrastructure \
  --startup-project src/ApiGestaoPedidos.Api \
  --context AplicacaoDbContext
```

**3. Executar a API**

```bash
dotnet run --project src/ApiGestaoPedidos.Api
```

**4. Executar os testes**

```bash
dotnet test
```

Após subir a API, a documentação estará disponível em:
https://localhost:{porta}/swagger

---

## Evolução futura

Para um cenário de produção com maior volume de dados, múltiplos times e necessidade de escalabilidade horizontal, a evolução natural seria a decomposição em **microsserviços orientados por domínio**:

| Serviço | Responsabilidade |
|---|---|
| Serviço de Clientes | Ciclo de vida de clientes |
| Serviço de Catálogo / Produtos | Produtos, preços e estoque |
| Serviço de Pedidos | Criação e fluxo de status |
| Serviço de Auditoria / Histórico | Armazenamento e consulta de eventos |

A comunicação entre serviços seria assíncrona via **RabbitMQ**, com eventos de domínio como:

- `PedidoCriado`
- `PedidoPago`
- `PedidoCancelado`
- `EstoqueDebitado`
- `ProdutoAtualizado`

Essa arquitetura permitiria escalabilidade independente por domínio, menor acoplamento entre contextos e maior resiliência operacional.
