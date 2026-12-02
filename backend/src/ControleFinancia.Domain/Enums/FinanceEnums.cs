namespace ControleFinancia.Domain.Enums;

public enum WorkspaceType
{
    Personal = 1,
    Shared = 2
}

public enum WorkspaceRole
{
    Owner = 1,
    Editor = 2,
    Viewer = 3
}

public enum AccountType
{
    Checking = 1,
    Wallet = 2,
    Savings = 3,
    Investment = 4
}

public enum CategoryType
{
    Income = 1,
    Expense = 2
}

public enum TransactionType
{
    Income = 1,
    Expense = 2,
    TransferOut = 3,
    TransferIn = 4
}

public enum TransactionStatus
{
    Pending = 1,
    Paid = 2
}

public enum CreditCardInvoiceStatus
{
    Open = 1,
    Closed = 2,
    Paid = 3
}

