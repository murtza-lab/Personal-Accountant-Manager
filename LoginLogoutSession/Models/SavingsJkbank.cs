using System;
using System.Collections.Generic;

namespace LoginLogoutSession.Models;

public partial class SavingsJkbank
{
    public DateOnly TransactionDate { get; set; }

    public string Description { get; set; } = null!;

    public decimal Amount { get; set; }

    public string IncomeSource { get; set; } = null!;

    public DateTime? CreatedDate { get; set; }

    public int SavingId { get; set; }
}
