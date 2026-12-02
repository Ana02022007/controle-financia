# Regras de Domínio e Plano de Implementação

## 1. Conceito Central: Multi-Espaço (`Workspace`)

O sistema atende **controle pessoal** e **controle familiar/casal** na mesma conta de usuário.

- Todo usuário ao se cadastrar recebe automaticamente um workspace padrão do tipo `Personal` (ex.: *"Minhas Finanças"*).
- Um usuário pode criar novos workspaces do tipo `Shared` (ex.: *"Casa"*, *"Casal"*) e convidar outras pessoas por e-mail/código.
- Todas as entidades financeiras (`Account`, `Category`, `Transaction`, `CreditCard`, `Budget`, `SavingsGoal`, `RecurringRule`) pertencem a um **`WorkspaceId`**, e registram **`CreatedByUserId`** para rastrear quem efetuou cada lançamento.
- **Papéis em `WorkspaceMember`:**
  - `Owner`: gerencia membros, configurações e todos os lançamentos.
  - `Editor`: cria, edita e exclui lançamentos, contas, cartões, metas e orçamentos.
  - `Viewer`: apenas visualização de extratos, faturas e relatórios.

---

## 2. Regras por Módulo

### 2.1 Contas e Saldos (`Account`)
- Tipos iniciais: `Checking` (Conta Corrente), `Wallet` (Carteira), `Savings` (Poupança), `Investment` (Investimento).
- Possui `InitialBalance` e `CurrentBalance` (ambos `decimal(18, 2)`), além de `RowVersion`.
- Apenas transações com status **`Paid`** alteram `CurrentBalance`. Transações **`Pending`** entram apenas no cálculo de **saldo previsto**.
- Contas podem ser arquivadas (`IsArchived = true`) caso já possuam histórico de transações, em vez de serem excluídas fisicamente.

### 2.2 Categorias (`Category`)
- Separadas por tipo: `Income` (Receita) ou `Expense` (Despesa).
- Campos: `Name`, `Type`, `ColorHex`, `IconKey`, `ParentCategoryId` (opcional para subcategorias futuras), `IsArchived`.
- Ao criar um novo `Workspace`, popular automaticamente um conjunto padrão de categorias em português (ex.: Salário, Freelance, Alimentação, Moradia, Transporte, Lazer, Saúde, Educação).

### 2.3 Transações e Transferências (`Transaction`)
- **Tipos:** `Income`, `Expense`, `TransferOut`, `TransferIn`.
- **Status:** `Pending` (Previsto / A pagar / A receber) ou `Paid` (Efetivado).
- **Moeda:** exclusivamente `BRL` (sem conversão cambial).
- **Transferência entre contas:**
  - Sempre exige `OriginAccountId != DestinationAccountId` (ambas pertencentes ao mesmo `WorkspaceId`) e `Amount > 0`.
  - Executada em uma única transação de banco (`BeginTransactionAsync`): cria 2 registros em `Transactions` ligados pelo mesmo `TransferGroupId` (`TransferOut` na origem e `TransferIn` no destino).
  - Atualização atômica dos saldos ordenada por `Account.Id` (menor `Guid` primeiro) para evitar deadlocks.
  - Em relatórios de Receitas vs. Despesas, registros `TransferOut`/`TransferIn` são ignorados para não inflar ganhos ou gastos.
  - Excluir ou estornar uma transferência reverte os dois lançamentos ligados pelo `TransferGroupId`.
- **Idempotência:**
  - Endpoints de criação de lançamento e transferência aceitam `IdempotencyKey` (GUID gerado pelo cliente).
  - Chave repetida para o mesmo workspace retorna o resultado original sem duplicar movimentações.

### 2.4 Cartão de Crédito (`CreditCard`, `CreditCardInvoice`, `CreditCardTransaction`)
- **`CreditCard`**: `Name`, `CreditLimit`, `ClosingDay` (1–31), `DueDay` (1–31), `DefaultAccountId` (opcional), `IsArchived`, `RowVersion`.
- **`CreditCardInvoice`** *(Fatura)*: agrupamento mensal (`ReferenceYear`, `ReferenceMonth`, `ClosingDate`, `DueDate`, `Status`: `Open`, `Closed`, `Paid`, `PaidAmount`, `PaidAt`).
- **Alocação automática de fatura pela data de fechamento:**
  - Compra realizada **antes** do dia de fechamento entra na fatura do mês corrente; realizada **no dia ou após** o fechamento entra na fatura do mês seguinte (ajustando dias 29–31 para o último dia válido do mês quando necessário).
- **Compras parceladas:**
  - Uma compra de R$ 1.200,00 em 3x cria um `InstallmentGroupId` e 3 lançamentos (`1/3`, `2/3`, `3/3`), cada um alocado na respectiva fatura mensal subsequente.
  - O **limite disponível** do cartão considera `CreditLimit - Soma(parcelas em faturas não pagas)`.
- **Pagamento de fatura (sem dupla contagem):**
  - Ao pagar uma fatura usando uma `Account`, debita-se o valor da `Account` (como saída vinculada à quitação da fatura, marcada para **não** somar novamente como despesa de categoria nos gráficos) e atualiza-se o status da `CreditCardInvoice` para `Paid`, liberando o limite do cartão.

### 2.5 Planejamento (`Budget`, `SavingsGoal`, `RecurringRule`)
- **Orçamentos (`Budget`):**
  - Teto mensal por `(WorkspaceId, CategoryId, Year, Month)` com `LimitAmount > 0`.
  - O consumo exibido soma despesas efetivadas/pendentes daquela categoria no mês (incluindo compras no cartão daquela categoria, sem contar pagamento de fatura).
- **Metas de Economia (`SavingsGoal`):**
  - `Title`, `TargetAmount`, `CurrentAmount`, `TargetDate` (opcional), `Status` (`Active`, `Completed`, `Archived`).
  - Aportes e resgates na meta registram histórico (`SavingsGoalContribution`) e podem opcionalmente vincular-se a uma transferência para conta de reserva/poupança.
- **Lançamentos Recorrentes (`RecurringRule`):**
  - Define regras mensais/semanais/anuais (`Title`, `Type`, `Amount`, `CategoryId`, `AccountId` ou `CreditCardId`, `DayOfMonth`, `StartDate`, `EndDate`, `IsActive`).
  - Pode gerar lançamentos futuros com status `Pending` para previsão de caixa do mês.

---

## 3. Plano de Implementação em 3 Fases

### Fase 1 — Fundação & Fluxo Financeiro Base (Atual)
1. **Setup do Monorepo e API .NET 10:** Solution com 4 camadas + projetos de testes, EF Core SQL Server, `ProblemDetails`, OpenAPI e Health Check.
2. **Autenticação e Workspaces:** Registro, Login (JWT + Refresh Token), criação automática do workspace pessoal, criação/convite/troca de workspace compartilhado.
3. **Núcleo Financeiro:** CRUD de Categorias (com seed inicial), Contas, Transações (Receita, Despesa, Pago/Pendente) e Transferências atômicas com `IdempotencyKey` + `RowVersion`.
4. **MVP Flutter (Web + Mobile):** Login, seletor de workspace, cadastro de conta/categoria, lançamento manual, extrato e resumo mensal.

### Fase 2 — Cartão de Crédito Completo
1. Modelagem e migrations de `CreditCard`, `CreditCardInvoice` e `CreditCardTransaction`.
2. Regra de cálculo de ciclo de fechamento/vencimento e geração de compras à vista e parceladas.
3. Endpoint e tela de Fatura (aberta/fechada/paga) e fluxo de Pagamento de Fatura integrado às Contas.

### Fase 3 — Planejamento Financeiro
1. `RecurringRule` (regras recorrentes e geração de lançamentos previstos).
2. `Budget` (tetos por categoria + progresso mensal + alertas visuais).
3. `SavingsGoal` (metas de economia e histórico de aportes).

