using System;
using System.Collections.Generic;

namespace LoginLogoutSession.Models;

public partial class BorrowPaidMoney
{
    public int Id { get; set; }

    public string PersonName { get; set; } = null!;

    public string TransactionType { get; set; } = null!;

    public decimal Amount { get; set; }

    public DateOnly TransactionDate { get; set; }

    public string? Description { get; set; }

    public DateTime? CreatedDate { get; set; }
}
