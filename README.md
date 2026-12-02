# Controle Financia

Sistema de gestão financeira **pessoal e familiar/casal** em moeda **BRL (R$)**, estruturado em Monorepo com **API em .NET 10 + SQL Server** e **Front-end único em Flutter (Web + Mobile)**.

## Estrutura

- [`docs/`](docs/): Documentação de arquitetura e regras de domínio ([architecture.md](docs/architecture.md), [domain-rules.md](docs/domain-rules.md)).
- [`backend/`](backend/): Solution `.NET 10` (`Domain`, `Application`, `Infrastructure`, `Api` e testes).
- `frontend/`: Aplicação Flutter Web + Mobile *(próxima etapa)*.

## Executando o Backend (.NET 10)

### Pré-requisitos
- [.NET SDK 10](https://dotnet.microsoft.com/)
- SQL Server (LocalDB, SQL Server Express/Developer local ou container Docker)

### Configuração local
A string de conexão padrão de desenvolvimento em [`appsettings.Development.json`](backend/src/ControleFinancia.Api/appsettings.Development.json) aponta para `(localdb)\mssqllocaldb`.
Se utilizar SQL Server local ou Docker, crie um arquivo `appsettings.Local.json` (ignorado pelo Git) ou configure via `dotnet user-secrets`.

### Build e Testes
```bash
dotnet restore backend/ControleFinancia.slnx
dotnet build backend/ControleFinancia.slnx
dotnet test backend/ControleFinancia.slnx
```

### Executar a API
```bash
dotnet run --project backend/src/ControleFinancia.Api
```
Endpoints iniciais:
- `GET /` — Informações da API
- `GET /health` — Health Check
- `GET /openapi/v1.json` — Especificação OpenAPI (em ambiente `Development`)
