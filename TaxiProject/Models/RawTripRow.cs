namespace TaxiProject.Models
{
    public class RawTripRow
    {
        public string? PickupTime { get; init; }
        public string? DropoffTime { get; init; }
        public string? PassengerCount { get; init; }
        public string? Distance { get; init; }
        public string? Flag { get; init; }
        public string? PULocation { get; init; }
        public string? DOLocation { get; init; }
        public string? FareAmount { get; init; }
        public string? TipAmount { get; init; }
    }
}
