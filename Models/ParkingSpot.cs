using System.Collections.Generic;
using ParkingManagement.Exceptions;

namespace ParkingManagement.Models{
    public enum VehicleSize{
        Small,
        Medium,
        Large
    }
    public abstract class ParkingSpot{
        public int Id {get;set;}
        public int SpotNumber {get; set;}
        public bool IsOccupied { get; private set; }
        public int FloorId {get; set;}
        // public int ActiveTicketId {get;set;}

        public abstract bool CanFitVehicle(Vehicle vehicle);

        public void Occupy(){
            if (IsOccupied) throw new SpotAlreadyOccupiedException(this.Id);
            IsOccupied = true;
        }

        public void Free(){
            if (!IsOccupied) throw new SpotAlreadyFreeException(this.Id);
            IsOccupied = false;
        }
    }

    public class Compact: ParkingSpot{
        
        public override bool CanFitVehicle(Vehicle vehicle){
            return vehicle.Size == VehicleSize.Small || vehicle.Size == VehicleSize.Medium;
        }
    }

    public class Large :ParkingSpot{
    
        public override bool CanFitVehicle(Vehicle vehicle){
            return vehicle.Size == VehicleSize.Small || vehicle.Size == VehicleSize.Medium || vehicle.Size == VehicleSize.Large;
        }
    }

    public class Handicapped : ParkingSpot{
        
        public override bool CanFitVehicle(Vehicle vehicle){
            return vehicle.Size == VehicleSize.Small || vehicle.Size == VehicleSize.Medium;
        }
    }
}