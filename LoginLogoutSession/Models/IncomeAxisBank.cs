using System;
using System.Collections.Generic;

namespace LoginLogoutSession.Models;

public partial class IncomeAxisBank
{
    public int IncomeId { get; set; }

    public DateOnly TransactionDate { get; set; }

    public string Description { get; set; } = null!;

    public decimal Amount { get; set; }

    public string IncomeSource { get; set; } = null!;

    public DateTime? CreatedDate { get; set; }
}
