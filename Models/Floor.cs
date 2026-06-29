using System.Collections.Generic;

namespace ParkingManagement.Models{
    public class Floor{
        public int Id {get;set;}
        public int FloorNumber {get;set;}
        public int ParkingLotId {get; set;}
        public ICollection<ParkingSpot> ParkingSpots {get;set;} =new List<ParkingSpot>();
    }
}