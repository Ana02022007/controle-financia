# Arquitetura — Controle Financia

## 1. Visão Geral

O **Controle Financia** é um sistema de gestão financeira **pessoal e familiar/casal**, em moeda única **BRL (R$)**, com lançamentos **100% manuais** no MVP, operando em:

- **Backend:** API REST em **.NET 10** com **Entity Framework Core** e **SQL Server**.
- **Frontend:** Aplicação única em **Flutter (Dart)** compilando para **Web** e **Mobile (Android/iOS)**.
- **Repositório:** Monorepo unificando backend, frontend e documentação.

---

## 2. Estrutura do Monorepo

```text
controle-financia/
├── .gitignore
├── README.md
├── docs/
│   ├── architecture.md             # Visão arquitetural e decisões técnicas
│   └── domain-rules.md             # Regras de negócio, modelo de dados e plano em fases
├── backend/
│   ├── ControleFinancia.slnx       # Solution .NET 10
│   ├── src/
│   │   ├── ControleFinancia.Domain/
│   │   ├── ControleFinancia.Application/
│   │   ├── ControleFinancia.Infrastructure/
│   │   └── ControleFinancia.Api/
│   └── tests/
│       ├── ControleFinancia.Domain.Tests/
│       └── ControleFinancia.Api.Tests/
└── frontend/                       # (Fase de setup Flutter) Web + Mobile
```

---

## 3. Arquitetura do Backend (.NET 10 + SQL Server)

O backend segue **Clean Architecture enxuta** com separação clara de responsabilidades:

```mermaid
flowchart LR
    Api["ControleFinancia.Api"] --> Application["ControleFinancia.Application"]
    Api --> Infrastructure["ControleFinancia.Infrastructure"]
    Infrastructure --> Application
    Application --> Domain["ControleFinancia.Domain"]
    Infrastructure --> Domain
```

- **`ControleFinancia.Domain`**: Entidades, Value Objects/Enums e regras de negócio puras. Zero dependências de frameworks externos.
- **`ControleFinancia.Application`**: Casos de uso (serviços/handlers), DTOs, validações e interfaces (`IAppDbContext`, serviços de autenticação/data).
- **`ControleFinancia.Infrastructure`**: `AppDbContext` (EF Core + SQL Server), configurações Fluent API, Migrations, JWT/Hash de senha e implementações de infraestrutura.
- **`ControleFinancia.Api`**: Endpoints REST (Minimal APIs ou Controllers), autenticação/autorização, CORS (para Flutter Web), OpenAPI, `ProblemDetails` e Health Checks.

### Decisões Técnicas para SQL Server

1. **Precisão monetária:** Todas as propriedades financeiras usam `decimal` em C# mapeado como `decimal(18, 2)` no SQL Server (`HasPrecision(18, 2)`). Nunca usar `float` ou `double`.
2. **Datas e fuso horário:**
   - Datas contábeis/de competência (data da compra, vencimento, fechamento): `DateOnly` (`date` no SQL Server).
   - Auditoria (`CreatedAt`, `UpdatedAt`): `DateTimeOffset` em UTC (`datetimeoffset`).
3. **Prevenção de ciclos de Cascade Delete:** O SQL Server não permite múltiplos caminhos de `ON DELETE CASCADE` apontando para a mesma tabela (ex.: `Workspace -> Account -> Transaction` e `Workspace -> Category -> Transaction`). Todas as FKs principais devem usar `DeleteBehavior.Restrict` (ou `NoAction`), com exclusões tratadas explicitamente na camada de aplicação.
4. **Concorrência e Integridade:**
   - `RowVersion` (`byte[]` com `.IsRowVersion()`) nas entidades com mutação concorrente (`Account`, `Transaction`, `CreditCard`, `CreditCardInvoice`).
   - Operações financeiras críticas (transferências, quitação de fatura) sempre dentro de `BeginTransactionAsync`.
   - Travamento/atualização determinística ordenada por `Guid` (menor `Id` primeiro) em transferências para evitar deadlocks.
   - `IdempotencyKey` (índice único por workspace/usuário) em lançamentos e transferências para evitar duplicação por clique duplo ou retry de rede mobile.

---

## 4. Arquitetura do Frontend (Flutter Web + Mobile)

- **Codebase único** com organização *feature-first* (`core/`, `shared/`, `features/`).
- **Roteamento:** `go_router` para navegação nativa no mobile e URLs reais na Web.
- **Cliente HTTP:** `dio` com interceptor de autenticação (`Authorization: Bearer <token>`), cabeçalho do workspace ativo (ex.: `X-Workspace-Id` ou via rota `/workspaces/{workspaceId}/...`) e renovação de token.
- **Layout Responsivo:** `Scaffold` adaptativo (`NavigationBar` em telas `< 600px` e `NavigationRail` em telas `>= 600px`).
- **CORS:** A API `.NET 10` deve habilitar política de CORS para as origens do Flutter Web.

