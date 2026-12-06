using System;
using System.Collections.Generic;

namespace LoginLogoutSession.Models;

public partial class UserCredential
{
    public string? UserName { get; set; }

    public string? UserPassword { get; set; }

    public string? EmailAddress { get; set; }

    public string? PhoneNumber { get; set; }

    public string? ConfirmPassword { get; set; }

    public string? Occupation { get; set; }

    public int UserId { get; set; }
}
