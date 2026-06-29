using System.Collections.Generic;

namespace ParkingManagement.Models{
    // Client-facing vehicle kind. The mapper turns this into the concrete
    // Vehicle subclass; each subclass then reports its own VehicleSize.
    public enum VehicleType{
        Motorcycle,
        Car,
        Truck
    }

    public abstract class Vehicle{
        public int Id {get;set;}
        public string LicensePlate {get;set;}

        public abstract VehicleSize Size { get; }   // each subclass returns its own

        // public string VehicleType {get;set;}  // optional, can be set in the constructor of each subclass

        public ICollection<ParkingTicket> Tickets {get;set;} =new List<ParkingTicket>();
    }

    public class MotorCycle: Vehicle{
        public override VehicleSize Size => VehicleSize.Small;
    }

    public class Car: Vehicle{
        public override VehicleSize Size => VehicleSize.Medium;
    }

    public class Truck: Vehicle{
        public override VehicleSize Size => VehicleSize.Large;
    }
}