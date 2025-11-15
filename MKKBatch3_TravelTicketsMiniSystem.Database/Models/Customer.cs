using System;
using System.Collections.Generic;

namespace MKKBatch3_TravelTicketsMiniSystem.Database.Models;

public partial class Customer
{
    public int CustomerId { get; set; }

    public string FullName { get; set; } = null!;

    public string? Email { get; set; }

    public string PhoneNumber { get; set; } = null!;
}
