namespace AbuAmmar.Api.Models;

public enum UserRole
{
    OwnerAdmin,
    Cashier
}

public enum PaymentMethod
{
    Cash,
    ElectronicWallet
}

public enum StockMovementType
{
    Incoming,
    Outgoing,
    Damaged,
    SaleDeduction,
    Return,
    Adjustment
}

public enum ReturnItemCondition
{
    Good,
    Damaged
}

public enum TestPaymentStatus
{
    Pending,
    Succeeded,
    Failed,
    Cancelled
}
