using System;
using System.Collections.Generic;

namespace MKKBatch3_TravelTicketsMiniSystem.Database.Models;

public partial class Ticket
{
    public int TicketId { get; set; }

    public int TripId { get; set; }

    public int CustomerId { get; set; }

    public int SeatNumbers { get; set; }

    public DateTime BookingDate { get; set; }

    public bool BookingStatus { get; set; }

    public bool IsPaid { get; set; }

    public decimal? TotalPrice { get; set; }
}
