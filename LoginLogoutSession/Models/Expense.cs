using System;
using System.Collections.Generic;

namespace LoginLogoutSession.Models;

public partial class Expense
{
    public int ExpenseId { get; set; }

    public DateOnly ExpenseDate { get; set; }

    public string Category { get; set; } = null!;

    public string Description { get; set; } = null!;

    public decimal Amount { get; set; }

    public int? UserId { get; set; }
}
