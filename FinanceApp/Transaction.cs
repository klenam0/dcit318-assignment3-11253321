using System;

namespace FinanceApp
{
    // immutable data model for a transaction
    public record Transaction(int Id, DateTime Date, decimal Amount, string Category);
}
