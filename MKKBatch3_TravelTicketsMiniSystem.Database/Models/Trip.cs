using System;
using System.Collections.Generic;

namespace MKKBatch3_TravelTicketsMiniSystem.Database.Models;

public partial class Trip
{
    public int TripId { get; set; }

    public string Departure { get; set; } = null!;

    public string Destination { get; set; } = null!;

    public DateTime? TravelDate { get; set; }

    public decimal? Price { get; set; }

    public int? TotalSeats { get; set; }

    public bool DeleteFlag { get; set; }
}
