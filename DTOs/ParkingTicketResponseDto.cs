using System.ComponentModel.DataAnnotations;
using ParkingManagement.Models;
namespace ParkingManagement.DTOs{
    public class ParkingTicketResponseDto{
        public int TicketId {get;init;}
        public string LicensePlate {get;init;}
        public int VehicleId {get;init;}
        public DateTime EntryTime {get;init;}
        public int FloorId {get;init;}
        public int SpotId {get;init;}
        public DateTime? ExitTime {get;init;}
        public decimal? Fee {get;init;}
        public bool IsClosed {get;init;}
        public FeeType FeeStrategyType {get;init;}
    }
}