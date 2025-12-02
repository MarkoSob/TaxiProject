namespace TaxiProject.Models
{
    public class TripRecord
    {
        public DateTime PickupDateTimeUtc { get; set; }
        public DateTime DropoffDateTimeUtc { get; set; }
        public byte PassengerCount { get; set; }
        public decimal TripDistance { get; set; }
        public string StoreAndFwdFlag { get; set; } = "";
        public short PULocationID { get; set; }
        public short DOLocationID { get; set; }
        public decimal FareAmount { get; set; }
        public decimal TipAmount { get; set; }
        public string DuplicateKey => $"{PickupDateTimeUtc:O}|{DropoffDateTimeUtc:O}|{PassengerCount}";
    }
}
