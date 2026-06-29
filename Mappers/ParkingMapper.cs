using System;
using ParkingManagement.DTOs;
using ParkingManagement.Models;

namespace ParkingManagement.Mappers{
    public static class ParkingMapper{
        public static ActiveVehicleResponseDto ToActiveVehicleResponseDto(ParkingTicket ticket){
            return new ActiveVehicleResponseDto{
                LicensePlate = ticket.Vehicle.LicensePlate,
                VehicleId = ticket.Vehicle.Id,
                EntryTime = ticket.IssuedAt,
                FloorId = ticket.ParkingSpot.FloorId,
                SpotId = ticket.ParkingSpot.Id,
                TicketId = ticket.Id
            };
        }

        public static ParkingTicketResponseDto ToDto(ParkingTicket ticket){
            return new ParkingTicketResponseDto{
                TicketId = ticket.Id,
                LicensePlate = ticket.Vehicle.LicensePlate,
                VehicleId = ticket.Vehicle.Id,
                EntryTime = ticket.IssuedAt,
                FloorId = ticket.ParkingSpot.FloorId,
                SpotId = ticket.ParkingSpot.Id,
                ExitTime = ticket.CompletedAt,
                Fee = ticket.Fee,
                IsClosed = ticket.IsClosed,
                FeeStrategyType = ticket.FeeStrategyType
            };
        }



    public static Vehicle ToModel(ParkVehicleRequestDto dto){
    Vehicle vehicle = dto.VehicleType switch
    {
        VehicleType.Motorcycle => new MotorCycle(),
        VehicleType.Car        => new Car(),
        VehicleType.Truck      => new Truck(),
        _ => throw new ArgumentException($"Unknown vehicle type: {dto.VehicleType}")
    };
    vehicle.LicensePlate = dto.LicensePlate;
    return vehicle;
}


        

        
    }
}