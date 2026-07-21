# BankIO

Ecossistema bancário de exemplo construído em **.NET 8**, com arquitetura de **microsserviços**, **DDD + CQRS** e comunicação **assíncrona via Kafka**. O projeto simula as operações centrais de um banco digital: cadastro e autenticação de contas, movimentações, transferências entre contas e cobrança automática de tarifas.

---

## Índice

- [O que o projeto faz](#o-que-o-projeto-faz)
- [Como funciona](#como-funciona)
- [Tecnologias utilizadas](#tecnologias-utilizadas)
- [Estrutura da solução](#estrutura-da-solução)
- [Endpoints da API](#endpoints-da-api)
- [Executando localmente com Docker](#executando-localmente-com-docker)
- [Fluxo ponta a ponta (runbook)](#fluxo-ponta-a-ponta-runbook)
- [Testes](#testes)
- [Documentação de arquitetura](#documentação-de-arquitetura)

---

## O que o projeto faz

O BankIO é composto por **três aplicações independentes**, cada uma com seu próprio banco de dados e ciclo de vida:

| Serviço | Tipo | Responsabilidade |
|---|---|---|
| **Conta Corrente** | API REST | Cadastro de contas, login (JWT), movimentações (débito/crédito), consulta de saldo, inativação e débito de tarifas. |
| **Transferência** | API REST | Efetua transferências entre contas, orquestrando débito na origem e crédito no destino (padrão *saga*). |
| **Tarifas** | Worker Kafka | Consome eventos de transferência realizada, registra a tarifa devida e publica o evento de tarifação. |

As operações de negócio disparam **eventos** que conectam os serviços de forma desacoplada. Uma transferência, por exemplo, resulta em uma tarifa cobrada automaticamente da conta de origem — tudo sem chamadas HTTP síncronas entre os serviços.

---

## Como funciona

### Arquitetura

Cada serviço segue **Clean/Onion Architecture** com quatro camadas, onde as dependências apontam sempre para dentro:

```
Domain          → (sem dependências)         regras e entidades de negócio
Application      → Domain                     casos de uso (CQRS via MediatR)
Infrastructure   → Application (+ Domain)     persistência, mensageria, segurança
Api / Worker     → Application + Infrastructure   composition root
```

Um projeto compartilhado (`src/Shared/BankIO.BuildingBlocks`) fornece blocos de construção reutilizados por todos os serviços: `Result/Error`, geração e validação de **JWT**, **idempotência**, políticas de **resiliência** e configuração de Swagger/MediatR.

### CQRS

A camada de aplicação separa **Commands** (escrita) de **Queries** (leitura), cada um com seu *handler* dedicado via **MediatR**. A validação de entrada é feita com **FluentValidation** através de um *pipeline behavior*. Exemplos de casos de uso na Conta Corrente: `Cadastrar`, `Login`, `Movimentar`, `Creditar`, `DebitarTarifa`, `Inativar`, `ConsultarSaldo`.

### Comunicação assíncrona (Kafka)

Os serviços se integram por eventos publicados em dois tópicos:

| Tópico | Publicado por | Consumido por |
|---|---|---|
| `transferencias-realizadas` | Transferência | Tarifas |
| `tarifacoes-realizadas` | Tarifas | Conta Corrente |

**Fluxo de uma transferência com tarifação:**

```
Transferência efetuada
        │  publica em transferencias-realizadas
        ▼
Worker de Tarifas registra a tarifa
        │  publica em tarifacoes-realizadas
        ▼
Conta Corrente debita a tarifa da conta de origem
```

### Persistência

Cada serviço possui seu **próprio banco de dados** (`BankIO.ContaCorrente`, `BankIO.Transferencia`, `BankIO.Tarifas`), hospedados na mesma instância de SQL Server. As **migrations são Code First** e aplicadas automaticamente na subida do serviço (*migrate-on-startup*), após o banco estar saudável. A escrita usa **Entity Framework Core** e leituras otimizadas usam **Dapper**.

> ⚠️ **Sobre a aplicação automática de migrations:** a estratégia de aplicar as migrations na subida da aplicação (*migrate-on-startup*) existe **apenas para facilitar o desenvolvimento e os testes locais** com Docker. **Não é recomendada para produção**, pois acopla o schema do banco ao ciclo de vida da aplicação, dificulta o controle de versões do banco e pode causar condições de corrida quando há múltiplas instâncias subindo simultaneamente. O ideal é aplicar as migrations em uma etapa dedicada de uma **pipeline de CI/CD** (ou via job/migração controlada), separada do deploy da aplicação, garantindo previsibilidade, rollback e auditoria das mudanças de schema.

---

## Tecnologias utilizadas

**Plataforma**
- .NET 8 (`net8.0`), C# com `Nullable` e `ImplicitUsings` habilitados

**APIs e aplicação**
- ASP.NET Core (Web API e Worker Service)
- MediatR (CQRS)
- FluentValidation
- Riok.Mapperly (mapeamento por código-fonte)
- Swashbuckle / Swagger (OpenAPI)

**Persistência**
- Entity Framework Core 8 (SQL Server) — escrita e migrations
- Dapper — leituras

**Mensageria**
- Apache Kafka 3.7 em modo **KRaft** (sem Zookeeper)
- KafkaFlow (produtor/consumidor + serialização JSON)

**Segurança**
- Autenticação JWT (`Microsoft.AspNetCore.Authentication.JwtBearer`)

**Resiliência**
- `Microsoft.Extensions.Http.Resilience`

**Testes**
- xUnit, FluentAssertions, NSubstitute
- Testcontainers (SQL Server) e `Microsoft.AspNetCore.Mvc.Testing`

**Infraestrutura**
- Docker & Docker Compose
- SQL Server 2022 (imagem oficial da Microsoft)

---

## Estrutura da solução

```
BankIO/
├── BankIO.sln
├── Directory.Build.props          # propriedades comuns (TFM, Nullable, ImplicitUsings)
├── docker-compose.yaml
├── docs/
│   ├── adr/                        # Architecture Decision Records
│   └── spec/                       # especificações por fase
├── src/
│   ├── ContaCorrente/
│   │   ├── BankIO.ContaCorrente.Domain
│   │   ├── BankIO.ContaCorrente.Application
│   │   ├── BankIO.ContaCorrente.Infrastructure
│   │   └── BankIO.ContaCorrente.Api          # porta 5001
│   ├── Transferencia/
│   │   ├── BankIO.Transferencia.Domain
│   │   ├── BankIO.Transferencia.Application
│   │   ├── BankIO.Transferencia.Infrastructure
│   │   └── BankIO.Transferencia.Api          # porta 5002
│   ├── Tarifas/
│   │   ├── BankIO.Tarifas.Domain
│   │   ├── BankIO.Tarifas.Application
│   │   ├── BankIO.Tarifas.Infrastructure
│   │   └── BankIO.Tarifas.Worker             # background service (sem porta)
│   └── Shared/
│       ├── BankIO.BuildingBlocks
│       └── BankIO.BuildingBlocks.AspNetCore
└── tests/
    ├── BankIO.ContaCorrente.Tests
    ├── BankIO.Transferencia.Tests
    └── BankIO.Tarifas.Tests
```

---

## Endpoints da API

### Conta Corrente — `http://localhost:5001`

| Método | Rota | Autenticação | Descrição |
|---|---|---|---|
| `POST` | `/cadastrar-contas` | Anônimo | Cadastra uma nova conta corrente. |
| `POST` | `/login` | Anônimo | Autentica e retorna um token JWT. |
| `PATCH` | `/contas/inativar` | JWT | Inativa a conta autenticada. |
| `POST` | `/movimentacoes` | JWT | Registra uma movimentação (débito/crédito). |
| `POST` | `/movimentacoes/credito` | JWT | Credita valor na conta. |
| `GET` | `/saldo` | JWT | Consulta o saldo da conta autenticada. |

### Transferência — `http://localhost:5002`

| Método | Rota | Autenticação | Descrição |
|---|---|---|---|
| `POST` | `/transferencias` | JWT | Efetua uma transferência entre contas. |

> A documentação interativa (Swagger UI) fica disponível em `http://localhost:5001/swagger` e `http://localhost:5002/swagger` no ambiente de desenvolvimento.

---

## Executando localmente com Docker

Toda a stack — SQL Server, Kafka, as duas APIs e o worker — sobe com um único comando via Docker Compose.

### Pré-requisitos

- [Docker](https://www.docker.com/) e Docker Compose instalados e em execução.
- Portas livres no host: `5001`, `5002`, `1433` (SQL Server) e `29092` (Kafka).

### Subindo o ambiente

Na raiz do projeto:

```bash
docker compose up -d --build
```

Isso irá:

1. Buildar as imagens das três aplicações a partir dos respectivos `Dockerfile`.
2. Subir o **SQL Server 2022** e o **Kafka** (com *healthchecks*).
3. Aguardar a infraestrutura ficar saudável antes de iniciar as aplicações.
4. Iniciar as aplicações, que aplicam suas **migrations automaticamente** e criam os databases se necessário.

### Serviços e portas

| Container | Porta host | Descrição |
|---|---|---|
| `bankio-sqlserver` | `1433` | SQL Server (3 databases na mesma instância) |
| `bankio-kafka` | `29092` | Broker Kafka (KRaft, single-node) |
| `bankio-contacorrente-api` | `5001` | API Conta Corrente |
| `bankio-transferencia-api` | `5002` | API Transferência |
| `bankio-tarifas-worker` | — | Worker de tarifas (sem porta exposta) |

### Verificando

```bash
# status dos containers
docker compose ps

# logs de um serviço específico
docker compose logs -f contacorrente-api
```

### Encerrando

```bash
# para os containers (mantém os dados nos volumes)
docker compose down

# para e remove também os volumes (SQL Server e Kafka)
docker compose down -v
```

### Configuração

As configurações sensíveis são injetadas por **variáveis de ambiente** no `docker-compose.yaml` (sobrescrevendo o `appsettings.json`):

- `ConnectionStrings__Default` — string de conexão apontando para o container `sqlserver`.
- `Kafka__BootstrapServers` — endereço do broker (`kafka:9092` na rede interna).
- `Tarifa__Valor` — valor da tarifa cobrada por transferência (padrão `2.00`).

> As credenciais no compose (senha do `sa`) são apenas para desenvolvimento. Em produção, use um gerenciador de segredos.

---

## Fluxo ponta a ponta (runbook)

Após `docker compose up -d --build`, valide o ecossistema completo:

1. **`POST /cadastrar-contas`** (2×) — cria conta de origem e destino; guarde os ids.
2. **`POST /login`** (origem) — obtenha o token JWT.
3. **`POST /movimentacoes/credito`** (origem) — dá saldo à conta de origem.
4. **`POST /transferencias`** (para a conta destino, autenticado) — retorna `204`.
5. **`GET /saldo`** (origem e destino) — confira o débito e o crédito.
6. **Kafka** — a transferência publica em `transferencias-realizadas` → o worker de Tarifas registra a tarifa e publica em `tarifacoes-realizadas` → a Conta Corrente debita a tarifa da origem. Consulte o saldo da origem novamente e confirme a redução pelo valor da tarifa.

Pode ser executado via **Swagger UI**, **Postman** ou **curl**.

---

## Testes

Cada serviço tem seu projeto de testes em `tests/`. Para executar toda a suíte:

```bash
dotnet test
```

Os testes usam **xUnit**, **FluentAssertions** e **NSubstitute**, com **Testcontainers** para testes de integração contra um SQL Server real e `WebApplicationFactory` para testes de API.

---
