using System.ComponentModel.DataAnnotations;

namespace ParkingManagement.DTOs{
    public class ActiveVehicleResponseDto{
        public string LicensePlate {get;init;}
        public int VehicleId {get;init;}
        public DateTime EntryTime {get;init;}
        public int FloorId {get;init;}
        public int SpotId {get;init;}
        public int TicketId {get;init;}
    }
}