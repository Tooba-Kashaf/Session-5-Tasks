using System.Collections.Generic;

namespace ParkingManagement.Models{
    public enum FeeType
{
    Hourly,    // Implicitly 0
    Daily, // Implicitly 1
    Flat,    // Implicitly 2
}
    public class ParkingTicket{
        public int Id {get;set;}
        public DateTime IssuedAt {get;set;}
        public DateTime? CompletedAt {get;set;}
        public bool IsClosed {get;set;}
        public int VehicleId {get;set;}
        public Vehicle Vehicle {get;set;}
        public Decimal? Fee {get;set;}
        public int ParkingSpotId {get;set;}
        public ParkingSpot ParkingSpot {get;set;}
        public FeeType FeeStrategyType {get;set;}
    }
}
